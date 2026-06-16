using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace IMSDataProvider
{
    public class VendorProvider
    {
        #region [Generate Vendor Code]
        /// <summary>
        /// Data Provider: Generate Vendor Code
        /// </summary>
        /// <returns></returns>
        public string GenerateVendorCode()
        {
            try
            {
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    string vendorCode = string.Empty;
                    decimal generateVendorCode = db.tbl_Vendor.Count();
                    if (generateVendorCode == 0) vendorCode = $"V001";
                    else vendorCode = "V00" + (++generateVendorCode);
                    return vendorCode;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Vendor List For Dropdown]
        /// <summary>
        /// Data Provider- VendorListForDropdown
        /// </summary>
        /// <returns></returns>
        public static List<VendorModel> VendorListForDropdown(string siteId)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                List<VendorModel> result = db.tbl_Vendor.Where(cc => cc.SiteId == siteId).Select(cc => new VendorModel
                {
                    VendorId = cc.VendorID,
                    VendorCode = cc.VendorCode,
                    VendorName = cc.VendorName,
                    MOP = cc.MOP,
                    MOPId = cc.MOPID,
                }).ToList();
                return result;
            }
        }
        #endregion

        public int CreateVendorLedger(VendorModel vendorModel)
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                Tbl_Ledger ledger = new Tbl_Ledger();
                ledger.AccountGroupID = 14;
                ledger.LedgerAccount = vendorModel.VendorId;
                string ledgerNamess = vendorModel.VendorName + vendorModel.VendorId;
                ledger.LedgerAccountName = ledgerNamess.Trim();
                ledger.CreatedBy = ledger.UpdatedBy = 1;
                ledger.IsSystemManaged = ledger.IsActive = true;
                ledger.CreatedDate = ledger.UpdatedDate = DateTime.Now;
                db.Tbl_Ledger.AddObject(ledger);
                db.SaveChanges();
                return vendorModel.VendorId;
            }
        }

        #region[Save Update Vendor]
        /// <summary>
        /// Data Provider : Save Update Vendor
        /// </summary>
        /// <param name="vendorModel"></param>
        /// <returns></returns>
        public int SaveUpdateVendor(VendorModel vendorModel)
        {
            try
            {
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    tbl_Vendor tblVendor = new tbl_Vendor();
                    Tbl_Ledger ledger = new Tbl_Ledger();

                    if (vendorModel.VendorId > 0) tblVendor = db.tbl_Vendor.Where(cc => cc.VendorID == vendorModel.VendorId).FirstOrDefault();
                    if (tblVendor != null)
                    {
                        tblVendor.VendorCode = vendorModel.VendorCode;
                        tblVendor.VendorName = vendorModel.VendorName;
                        tblVendor.GSTNo = vendorModel.GSTNo;
                        tblVendor.PANNo = vendorModel.PANNo;
                        tblVendor.TINNo = vendorModel.TINNo;
                        tblVendor.VendorAdd = vendorModel.VendorAdd;
                        tblVendor.MOP = vendorModel.MOP;
                        tblVendor.MOPID = vendorModel.MOPId;
                        tblVendor.Country = vendorModel.Country;
                        tblVendor.State = vendorModel.State;
                        tblVendor.City = vendorModel.City;
                        tblVendor.Pin = vendorModel.Pin;
                        tblVendor.ContactNo1 = vendorModel.ContactNo1;
                        tblVendor.ContactNo2 = vendorModel.ContactNo2;
                        tblVendor.EmailId = vendorModel.EmailId;
                        tblVendor.Website = vendorModel.Website;
                        tblVendor.AccountNo = vendorModel.AccountNo;
                        tblVendor.SalesRep = vendorModel.SalesRep;
                        tblVendor.SalesRepContNo = vendorModel.SalesRepContNo;
                        tblVendor.UserId = vendorModel.UserId;
                        tblVendor.UserPwd = vendorModel.UserPwd;
                        tblVendor.CompId = vendorModel.CompId;
                        tblVendor.SiteId = vendorModel.SiteId;
                        if (vendorModel.VendorId == 0)
                        {
                            db.tbl_Vendor.AddObject(tblVendor);
                            db.SaveChanges();
                        }
                        ledger.AccountGroupID = 14;
                        ledger.LedgerAccount = 100 + tblVendor.VendorID;
                        string ledgerNamess = vendorModel.VendorName + tblVendor.VendorID;
                        ledger.LedgerAccountName = ledgerNamess.Trim();
                        ledger.CreatedBy = ledger.UpdatedBy = 1;
                        ledger.IsSystemManaged = ledger.IsActive = true;
                        ledger.UpdatedDate = DateTime.Now;
                        ledger.VendorID = tblVendor.VendorID;
                        if (vendorModel.VendorId == 0)
                        {
                            ledger.CreatedDate = DateTime.Now;
                            db.Tbl_Ledger.AddObject(ledger);
                        }
                        db.SaveChanges();
                    }
                    return vendorModel.VendorId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }
        #endregion

        #region [Get Vendors For Grid]
        /// <summary>
        /// Data Provider- Get Vendor For Grid
        /// </summary>
        /// <returns></returns>
        public List<VendorModel> GetVendorForGrid()
        {
            using (RetailERPEntities db = new RetailERPEntities())
            {
                List<VendorModel> result = db.tbl_Vendor.Select(cc => new VendorModel
                {
                    VendorId = cc.VendorID,
                    VendorCode = cc.VendorCode,
                    VendorName = cc.VendorName,
                    GSTNo = cc.GSTNo,
                    PANNo = cc.PANNo,
                    TINNo = cc.TINNo,
                    VendorAdd = cc.VendorAdd,
                    MOP = cc.MOP,
                    MOPId = cc.MOPID,
                    Country = cc.Country,
                    State = cc.State,
                    City = cc.City,
                    Pin = cc.Pin,
                    ContactNo1 = cc.ContactNo1,
                    ContactNo2 = cc.ContactNo2,
                    EmailId = cc.EmailId,
                    Website = cc.Website,
                    AccountNo = cc.AccountNo,
                    SalesRep = cc.SalesRep,
                    SalesRepContNo = cc.SalesRepContNo,
                    UserId = cc.UserId,
                    UserPwd = cc.UserPwd,
                    CompId = cc.CompId,
                    SiteId = cc.SiteId,

                }).ToList();
                return result.OrderByDescending(cc => cc.VendorId).ToList();
            }
        }
        #endregion

        #region [Delete Vendor]
        /// <summary>
        /// Data Provider - Delete Vendor
        /// </summary>
        /// <param name="vendorId"></param>
        /// <returns></returns>
        public int DeleteVendor(int vendorId)
        {
            try
            {
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    //Tbl_SalesDocVoucherDetail 
                    tbl_Vendor tblVendor = new tbl_Vendor();
                    Tbl_Ledger tblLedger = new Tbl_Ledger();
                    Tbl_LedgerTransaction tblLedgerTransaction = new Tbl_LedgerTransaction();
                    bool result = false;
                    tblVendor = db.tbl_Vendor.SingleOrDefault(cc => cc.VendorID == vendorId);
                    tblLedger = db.Tbl_Ledger.SingleOrDefault(cc => cc.VendorID == vendorId);

                    int ledgerId = db.Tbl_Ledger.Where(cc => cc.VendorID == vendorId).Select(cc => cc.LedgerID).FirstOrDefault();
                    tblLedgerTransaction = db.Tbl_LedgerTransaction.SingleOrDefault(cc => cc.LedgerID == ledgerId);

                    bool IsUsed = db.Tbl_LedgerTransaction.Any(cc => cc.LedgerID == ledgerId);
                    if (!IsUsed)
                    {
                        if (tblVendor != null && tblLedger != null)
                        {
                            db.tbl_Vendor.DeleteObject(tblVendor);
                            db.Tbl_Ledger.DeleteObject(tblLedger);
                            result = db.SaveChanges() > 0 ? true : false;
                        }
                        return (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                    }
                    else return (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
                }
            }
            catch (Exception) { return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        public int DeleteLocalVendor(int vendorId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetSwiftImsConnectionString()))
                {
                    conn.Open();
                    int? ledgerId = null;

                    using (SqlCommand cmd = new SqlCommand("SELECT LedgerID FROM Tbl_Ledger WHERE VendorID = @VendorID", conn))
                    {
                        cmd.Parameters.AddWithValue("@VendorID", vendorId);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            ledgerId = Convert.ToInt32(result);
                        }
                    }

                    if (ledgerId.HasValue)
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM Tbl_LedgerTransaction WHERE LedgerID = @LedgerID", conn))
                        {
                            cmd.Parameters.AddWithValue("@LedgerID", ledgerId.Value);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                            {
                                return (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
                            }
                        }
                    }

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            if (ledgerId.HasValue)
                            {
                                using (SqlCommand cmd = new SqlCommand("DELETE FROM Tbl_Ledger WHERE VendorID = @VendorID", conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@VendorID", vendorId);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            using (SqlCommand cmd = new SqlCommand("DELETE FROM tbl_LocalVendor WHERE VendorID = @VendorID", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@VendorID", vendorId);
                                if (cmd.ExecuteNonQuery() <= 0)
                                {
                                    tran.Rollback();
                                    return (int)ScreenMessageEnum.SomethingWentWorng;
                                }
                            }

                            tran.Commit();
                            return (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                        }
                        catch
                        {
                            tran.Rollback();
                            return (int)ScreenMessageEnum.SomethingWentWorng;
                        }
                    }
                }
            }
            catch (Exception) { return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        public int GetMOPIdbyVendorId(int vendorId)
        {
            try
            {
                using (RetailERPEntities db = new RetailERPEntities())
                {
                    int mopId = db.tbl_Vendor.Where(cc => cc.VendorID == vendorId)
                        .Select(cc => cc.MOPID).FirstOrDefault();
                    return mopId;
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public string GenerateLocalVendorCode()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetSwiftImsConnectionString()))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM tbl_LocalVendor", conn))
                {
                    conn.Open();
                    int vendorCount = Convert.ToInt32(cmd.ExecuteScalar());
                    if (vendorCount == 0)
                    {
                        return "V001";
                    }
                    return "V00" + (vendorCount + 1);
                }
            }
            catch (Exception) { return string.Empty; }
        }

        public int SaveUpdateLocalVendor(VendorModel vendorModel)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetSwiftImsConnectionString()))
                {
                    conn.Open();

                    if (vendorModel.VendorId > 0)
                    {
                        using (SqlCommand cmd = new SqlCommand(BuildLocalVendorUpdateSql(), conn))
                        {
                            AddLocalVendorParameters(cmd, vendorModel);
                            cmd.Parameters.AddWithValue("@VendorID", vendorModel.VendorId);
                            if (cmd.ExecuteNonQuery() <= 0)
                            {
                                return (int)ScreenMessageEnum.SomethingWentWorng;
                            }
                        }
                        return (int)ScreenMessageEnum.RecordUpdatedSuccessfully;
                    }
                    

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            int vendorId;
                            using (SqlCommand cmd = new SqlCommand(BuildLocalVendorInsertSql(), conn, tran))
                           {
                                AddLocalVendorParameters(cmd, vendorModel);
                                vendorId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            string ledgerAccountName = (vendorModel.VendorName + vendorId).Trim();
                            using (SqlCommand cmd = new SqlCommand(BuildLocalVendorLedgerInsertSql(), conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@VendorID", vendorId);
                                cmd.Parameters.AddWithValue("@LedgerAccount", 100 + vendorId);
                                cmd.Parameters.AddWithValue("@LedgerAccountName", ledgerAccountName);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                            return (int)ScreenMessageEnum.RecordSavedSuccessfully;
                        }
                        catch
                        {
                            tran.Rollback();
                            return (int)ScreenMessageEnum.SomethingWentWorng;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return (int)ScreenMessageEnum.SomethingWentWorng;
            }
        }

        private static string GetSwiftImsConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["SwiftIMS"].ConnectionString;
        }

        private static void AddLocalVendorParameter(SqlCommand cmd, string name, object value)
        {
            cmd.Parameters.AddWithValue(name, value ?? (object)DBNull.Value);
        }

        private static void AddLocalVendorParameters(SqlCommand cmd, VendorModel vendorModel)
        {
            AddLocalVendorParameter(cmd, "@VendorCode", vendorModel.VendorCode);
            AddLocalVendorParameter(cmd, "@VendorName", vendorModel.VendorName);
            AddLocalVendorParameter(cmd, "@GSTNo", vendorModel.GSTNo);
            AddLocalVendorParameter(cmd, "@PANNo", vendorModel.PANNo);
            AddLocalVendorParameter(cmd, "@TINNo", vendorModel.TINNo);
            AddLocalVendorParameter(cmd, "@VendorAdd", vendorModel.VendorAdd);
            AddLocalVendorParameter(cmd, "@MOPID", vendorModel.MOPId);
            AddLocalVendorParameter(cmd, "@MOP", vendorModel.MOP);
            AddLocalVendorParameter(cmd, "@Country", vendorModel.Country);
            AddLocalVendorParameter(cmd, "@State", vendorModel.State);
            AddLocalVendorParameter(cmd, "@City", vendorModel.City);
            AddLocalVendorParameter(cmd, "@Pin", vendorModel.Pin);
            AddLocalVendorParameter(cmd, "@ContactNo1", vendorModel.ContactNo1);
            AddLocalVendorParameter(cmd, "@ContactNo2", vendorModel.ContactNo2);
            AddLocalVendorParameter(cmd, "@EmailId", vendorModel.EmailId);
            AddLocalVendorParameter(cmd, "@Website", vendorModel.Website);
            AddLocalVendorParameter(cmd, "@AccountNo", vendorModel.AccountNo);
            AddLocalVendorParameter(cmd, "@SalesRep", vendorModel.SalesRep);
            AddLocalVendorParameter(cmd, "@SalesRepContNo", vendorModel.SalesRepContNo);
            AddLocalVendorParameter(cmd, "@UserId", vendorModel.UserId);
            AddLocalVendorParameter(cmd, "@UserPwd", vendorModel.UserPwd);
            AddLocalVendorParameter(cmd, "@CompId", vendorModel.CompId);
            AddLocalVendorParameter(cmd, "@SiteId", vendorModel.SiteId);
            AddLocalVendorParameter(cmd, "@CrCardNo", vendorModel.CrCardNo);
        }

        private static string BuildLocalVendorInsertSql()
        {
            return @"INSERT INTO tbl_LocalVendor
                (VendorCode, VendorName, GSTNo, PANNo, TINNo, VendorAdd, MOPID, MOP, Country, State, City, Pin,
                 ContactNo1, ContactNo2, EmailId, Website, AccountNo, SalesRep, SalesRepContNo, UserId, UserPwd, CompId, SiteId, CrCardNo)
                VALUES
                (@VendorCode, @VendorName, @GSTNo, @PANNo, @TINNo, @VendorAdd, @MOPID, @MOP, @Country, @State, @City, @Pin,
                 @ContactNo1, @ContactNo2, @EmailId, @Website, @AccountNo, @SalesRep, @SalesRepContNo, @UserId, @UserPwd, @CompId, @SiteId, @CrCardNo);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
        }

        private static string BuildLocalVendorUpdateSql()
        {
            return @"UPDATE tbl_LocalVendor SET
                VendorCode = @VendorCode,
                VendorName = @VendorName,
                GSTNo = @GSTNo,
                PANNo = @PANNo,
                TINNo = @TINNo,
                VendorAdd = @VendorAdd,
                MOPID = @MOPID,
                MOP = @MOP,
                Country = @Country,
                State = @State,
                City = @City,
                Pin = @Pin,
                ContactNo1 = @ContactNo1,
                ContactNo2 = @ContactNo2,
                EmailId = @EmailId,
                Website = @Website,
                AccountNo = @AccountNo,
                SalesRep = @SalesRep,
                SalesRepContNo = @SalesRepContNo,
                UserId = @UserId,
                UserPwd = @UserPwd,
                CompId = @CompId,
                SiteId = @SiteId,
                CrCardNo = @CrCardNo
                WHERE VendorID = @VendorID";
        }

        private static string BuildLocalVendorLedgerInsertSql()
        {
            return @"INSERT INTO Tbl_Ledger
                (AccountGroupID, LedgerAccount, LedgerAccountName, CreatedBy, UpdatedBy, IsSystemManaged, IsActive, CreatedDate, UpdatedDate, VendorID, IsDeleted)
                VALUES
                (14, @LedgerAccount, @LedgerAccountName, 1, 1, 1, 1, GETDATE(), GETDATE(), @VendorID, 0)";
        }
    }
}
