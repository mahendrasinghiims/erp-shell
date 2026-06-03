using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;

namespace IMS
{
    public enum EodStorageTable
    {
        TblEODFile = 1,
        TblEODLink = 2
    }

    public sealed class EodUploadSaveRequest
    {
        public FileUpload FileUpload { get; set; }
        public string GeneratedFileName { get; set; }
        public string OriginalFileName { get; set; }
        public string SaleType { get; set; }
        public Page Page { get; set; }
        public EodStorageTable StorageTable { get; set; }

        // Optional metadata used by specific tables
        public string Shift { get; set; }
        public string Description { get; set; }
        public string SaleDocId { get; set; }
        public string SaleDocDate { get; set; }
        public string LinkName { get; set; }
        public string SaleLinkPrefix { get; set; }
    }

    public static class EodOneDriveUploader
    {
        public static async Task<string> UploadAndSaveAsync(EodUploadSaveRequest request)
        {
            if (request == null) throw new ArgumentNullException("request");
            if (request.FileUpload == null) throw new ArgumentNullException("FileUpload");
            if (!request.FileUpload.HasFile) throw new ArgumentException("No file selected for upload.");
            if (request.Page == null) throw new ArgumentNullException("Page");
            if (string.IsNullOrWhiteSpace(request.GeneratedFileName)) throw new ArgumentException("GeneratedFileName is required.");
            if (string.IsNullOrWhiteSpace(request.OriginalFileName)) throw new ArgumentException("OriginalFileName is required.");
            if (string.IsNullOrWhiteSpace(request.SaleType)) throw new ArgumentException("SaleType is required.");

            try
            {
                // Reuse the existing upload transport so old code remains untouched.
                string webUrl = await OneDriveApiUploader.UploadFileToApiAsync(request.FileUpload, request.GeneratedFileName);
                if (string.IsNullOrWhiteSpace(webUrl))
                    throw new Exception("API returned empty URL.");

                SaveMetadata(request);
                return webUrl;
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Upload failed: Network issue. " + ex.Message);
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                throw new Exception("Upload timed out. Please try again.");
            }
            catch
            {
                throw;
            }
        }

        private static void SaveMetadata(EodUploadSaveRequest request)
        {
            if (request.StorageTable == EodStorageTable.TblEODFile)
            {
                SaveToEodFile(request);
                return;
            }

            SaveToEodLink(request);
        }

        private static void SaveToEodFile(EodUploadSaveRequest request)
        {
            string saleLink = BuildSaleLink(request.SaleLinkPrefix, request.GeneratedFileName, "FileUpload/");
            string initDate = ResolveInitDate(request.Page);
            string shift = request.Shift ?? string.Empty;
            string description = string.IsNullOrWhiteSpace(request.Description) ? "DirectFile" : request.Description;

            string sql = "INSERT INTO [tbl_EODFile] ([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect) VALUES(" +
                         "'" + EscapeSql(request.SaleType) + "'," +
                         "'" + EscapeSql(saleLink) + "'," +
                         "'" + EscapeSql(request.OriginalFileName) + "'," +
                         "'" + EscapeSql(description) + "'," +
                         "'" + EscapeSql(ToStringSafe(request.Page.Session["EId"])) + "'," +
                         "'" + EscapeSql(ToStringSafe(request.Page.Session["VId"])) + "'," +
                         "'" + EscapeSql(ToStringSafe(request.Page.Session["SId"])) + "'," +
                         "'" + EscapeSql(initDate) + "'," +
                         "'" + EscapeSql(shift) + "',1)";

            if (!Query.ShowResult.DMLanguage(sql))
                throw new Exception("Failed to insert record into tbl_EODFile.");
        }

        private static void SaveToEodLink(EodUploadSaveRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SaleDocId))
                throw new ArgumentException("SaleDocId is required for tbl_EODlink.");
            if (string.IsNullOrWhiteSpace(request.SaleDocDate))
                throw new ArgumentException("SaleDocDate is required for tbl_EODlink.");

            // Same relative path shape as tbl_EODFile / OneDriveApiUploader so GetDownloadUrl works.
            string saleLink = BuildSaleLink(request.SaleLinkPrefix, request.GeneratedFileName, "FileUpload/");
            string linkName = string.IsNullOrWhiteSpace(request.LinkName) ? request.OriginalFileName : request.LinkName;

            string sql = "INSERT INTO [tbl_EODlink] ([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES(" +
                         "'" + EscapeSql(request.SaleDocId) + "'," +
                         "'" + EscapeSql(request.SaleDocDate) + "'," +
                         "'" + EscapeSql(request.SaleType) + "'," +
                         "'" + EscapeSql(saleLink) + "'," +
                         "'" + EscapeSql(linkName) + "')";

            if (!Query.ShowResult.DMLanguage(sql))
                throw new Exception("Failed to insert record into tbl_EODlink.");
        }

        /// <summary>
        /// Uses request.SaleDocId if set; otherwise reads txtDocNo from the page (typical EOD forms).
        /// </summary>
        private static string ResolveSaleDocIdForLink(EodUploadSaveRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.SaleDocId))
                return request.SaleDocId.Trim();
            return FindTextBoxText(request?.Page, "txtDocNo") ?? string.Empty;
        }

        /// <summary>
        /// Uses request.SaleDocDate if set; otherwise txtDate, then datepicker (Fuel), then today.
        /// </summary>
        private static string ResolveSaleDocDateForLink(EodUploadSaveRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.SaleDocDate))
                return request.SaleDocDate.Trim();
            string d = FindTextBoxText(request?.Page, "txtDate");
            if (string.IsNullOrWhiteSpace(d))
                d = FindTextBoxText(request?.Page, "datepicker");
            return string.IsNullOrWhiteSpace(d) ? DateTime.Today.ToString("dd-MMM-yyyy") : d.Trim();
        }

        private static string FindTextBoxText(Page page, string controlId)
        {
            if (page == null || string.IsNullOrEmpty(controlId)) return null;
            try
            {
                Control root = page.Master != null ? page.Master.FindControl("ContentPlaceHolder1") : page;
                if (root == null) root = page;
                var tb = FindControlRecursive(root, controlId) as TextBox;
                if (tb != null) return tb.Text;
                tb = FindControlRecursive(page, controlId) as TextBox;
                return tb != null ? tb.Text : null;
            }
            catch
            {
                return null;
            }
        }

        private static Control FindControlRecursive(Control parent, string id)
        {
            if (parent == null || string.IsNullOrEmpty(id)) return null;
            if (parent.ID == id) return parent;
            foreach (Control c in parent.Controls)
            {
                var found = FindControlRecursive(c, id);
                if (found != null) return found;
            }
            return null;
        }

        private static string BuildSaleLink(string saleLinkPrefix, string generatedFileName, string defaultPrefix)
        {
            string prefix = saleLinkPrefix;
            if (prefix == null)
                prefix = defaultPrefix;

            return (prefix + generatedFileName).Replace("\\", "/");
        }

        private static string ResolveInitDate(Page page)
        {
            if (page == null) return DateTime.Today.ToString("dd-MMM-yyyy");
            try
            {
                var cph = page.Master != null ? page.Master.FindControl("ContentPlaceHolder1") : null;
                if (cph != null)
                {
                    var txtDate = cph.FindControl("txtDate") as TextBox;
                    if (txtDate != null && !string.IsNullOrWhiteSpace(txtDate.Text))
                        return txtDate.Text.Trim();
                }
            }
            catch
            {
            }

            return DateTime.Today.ToString("dd-MMM-yyyy");
        }

        private static string ToStringSafe(object value)
        {
            return value == null ? string.Empty : Convert.ToString(value);
        }

        private static string EscapeSql(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input.Replace("'", "''");
        }

        public static string BuildLottoUploadPath(Page page, string dateText, string originalFileName)
        {
            string siteId = page != null && page.Session["SId"] != null ? page.Session["SId"].ToString() : "UnknownSite";
            string yearMonth = DateTime.Now.ToString("MMM-yyyy");
            string datePart = !string.IsNullOrWhiteSpace(dateText) ? dateText.Trim() : DateTime.Now.ToString("dd-MMM-yyyy");
            string unique = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            return string.Format("{0}/{1}/{2}_{3}_Lotto{4}", siteId, yearMonth, datePart, unique, Path.GetExtension(originalFileName));
        }
    }
}
