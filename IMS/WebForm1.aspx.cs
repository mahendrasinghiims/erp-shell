using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Text;
using System.Net;
using System.Net.Mail;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.Script.Services;
namespace IMS
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataTable dt = Query.ShowResult.FetchDataTable("EXEC [dbo].[KillSleepingSessionsForSA]");

                //try
                //{
                //    string domain = "dapretailerp.com";
                //    string emailFrom = "administrator@dapretailerp.com";// ConfigurationManager.AppSettings["EmailFrom"];
                //    string password = "BLOHN9fF9pDe1uaTVH2rFkNq/wz0kGg2zl81rg7Qw4VA";// ConfigurationManager.AppSettings["Password"];
                //    int port = 25;// Convert.ToInt32(ConfigurationManager.AppSettings["Port"]);
                //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //    SmtpClient smtp = new SmtpClient(domain, port);
                //    smtp.EnableSsl = false;
                //    smtp.UseDefaultCredentials = true;
                //    smtp.Credentials = new System.Net.NetworkCredential(emailFrom.Trim(), password.Trim());
                //    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                //    MailMessage mm = new MailMessage(emailFrom.Trim(), "mahendra.singh.iims@gmail.com");
                //    mm.Subject = "Advance Payment Detail";
                //    mm.Body = "Advance Payment Detail";
                //    //mm.Attachments.Add(new Attachment(new MemoryStream(bytes), "AdvancePayment.pdf"));
                //    mm.IsBodyHtml = true;
                //    smtp.Send(mm);

                //    Console.WriteLine("Email sent successfully!");
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Email sent successfully!');", true);                   


                //}
                //catch (Exception ex)
                //{
                //    error.InnerText = ex.InnerException.InnerException.ToString();
                //    //Console.WriteLine(ex.InnerException.Message);
                //    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('OOPs ! Error sending email:'" + ex.InnerException.Message + "'');", true);
                //}
                //port587();
                portTesting();
            }
        }
        //private void Getdata(string Database)
        //{
        //    string connectionString = "Data Source=107.6.112.122;Initial Catalog=" + Database + ";User ID=sa;Password=Uspl@2021;MultipleActiveResultSets=True;Application Name=EntityFramework;Connection Timeout=10000";
        //    string scriptFilePath = "D:/Unilink/Working Project/ERP WORKING/ERP/Back Up/ERP SHALL/ERP Super admin/IMS/SiteDoc/retailerp.sql";
        //    string function = "D:/Unilink/Working Project/ERP WORKING/ERP/Back Up/ERP SHALL/ERP Super admin/IMS/SiteDoc/retailerp.sql";
        //    using (SqlConnection connection = new SqlConnection(connectionString))
        //    {
        //        connection.Open();

        //        string script = File.ReadAllText(scriptFilePath);
        //        using (SqlCommand command = new SqlCommand(script, connection))
        //        {
        //            command.CommandTimeout = 600;
        //            command.ExecuteNonQuery();
        //        }
        //        string functionfile = File.ReadAllText(scriptFilePath);
        //        using (SqlCommand command = new SqlCommand(functionfile, connection))
        //        {
        //            command.CommandTimeout = 600;
        //            command.ExecuteNonQuery();
        //        }

        //        connection.Close();
        //    }

        //    Console.WriteLine("Script executed successfully on the database.");
        //    Console.ReadLine();
        //}
        //private void CreateStoreProcedure(string Database)
        //{
        //    string connectionString = "Data Source = 107.6.112.122; Initial Catalog = " + Database + "; User ID = sa; Password = Uspl@2021; MultipleActiveResultSets = True; Application Name = EntityFramework; Connection Timeout = 10000";
        //    //string sourceConnectionString = "Data Source = 107.6.112.122; Initial Catalog = RetailERPDb; User ID = sa; Password = Uspl@2021; MultipleActiveResultSets = True; Application Name = EntityFramework; Connection Timeout = 10000";
        //    //string connectionString = "Data Source=YourServer;Initial Catalog=YourDatabase;Integrated Security=True";
        //    string filePath = "D:/Unilink/Working Project/ERP WORKING/ERP/Back Up/ERP SHALL/ERP Super admin/IMS/SiteDoc/spscript.sql"; // Replace with the path to your SQL file

        //    string fileContent = File.ReadAllText(filePath);
        //    string[] procedureDefinitions = fileContent.Split(new[] { "GO" }, StringSplitOptions.RemoveEmptyEntries);

        //    using (SqlConnection connection = new SqlConnection(connectionString))
        //    {
        //        connection.Open();

        //        foreach (string procedureDefinition in procedureDefinitions)
        //        {
        //            SqlCommand command = new SqlCommand(procedureDefinition, connection);
        //            command.ExecuteNonQuery();
        //        }
        //    }
        //}

        private void port587()
        {
            try
            {
                string domain = "dapretailerp.com";
                string emailFrom = "administrator@dapretailerp.com";// ConfigurationManager.AppSettings["EmailFrom"];
                string password = "BLOHN9fF9pDe1uaTVH2rFkNq/wz0kGg2zl81rg7Qw4VA";// ConfigurationManager.AppSettings["Password"];
                int port = 587;// Convert.ToInt32(ConfigurationManager.AppSettings["Port"]);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                SmtpClient smtp = new SmtpClient(domain, port);
                smtp.EnableSsl = false;
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = new System.Net.NetworkCredential(emailFrom.Trim(), password.Trim());
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                MailMessage mm = new MailMessage(emailFrom.Trim(), "mahendra.singh.iims@gmail.com");
                mm.Subject = "Advance Payment Detail";
                mm.Body = "Advance Payment Detail";
                //mm.Attachments.Add(new Attachment(new MemoryStream(bytes), "AdvancePayment.pdf"));
                mm.IsBodyHtml = true;
                smtp.Send(mm);

                Console.WriteLine("Email sent successfully!");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Email sent successfully!');", true);

            }
            catch (Exception ex)
            {
                error.InnerText = ex.InnerException.InnerException.ToString();
            }
        }
        public  void portTesting()
        {
            try
            {
                string smtpServer = "email-smtp.ca-central-1.amazonaws.com";
                string smtpUsername = "AKIAXHPBCZD7FNKNY5X7";
                string password = "BLOHN9fF9pDe1uaTVH2rFkNq/wz0kGg2zl81rg7Qw4VA";
                string emailFrom = "administrator@dapretailerp.com"; // must be verified in SES
                int port = 587;

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (SmtpClient smtp = new SmtpClient(smtpServer, port))
                {
                    smtp.EnableSsl = true; // Triggers STARTTLS on port 587
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(smtpUsername, password);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                    using (MailMessage mm = new MailMessage(emailFrom, "mahendra.singh.iims@gmail.com"))
                    {
                        mm.Subject = "Advance Payment Detail";
                        mm.Body = "Advance Payment Detail";
                        mm.IsBodyHtml = true;

                        smtp.Send(mm);
                    }
                }

                Console.WriteLine("Email sent successfully!");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Email sent successfully!');", true);
            }
            catch (Exception ex)
            {
                error.InnerText = ex.ToString(); // Use ex.ToString() to see full exception details
            }

        }
    }
}


