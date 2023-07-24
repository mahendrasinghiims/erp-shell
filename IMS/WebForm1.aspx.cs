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
namespace IMS
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            //string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString();

            //using (SqlConnection connection = new SqlConnection(connectionString))
            //{
            //    connection.Open();

            //    string createDatabaseQuery = "CREATE DATABASE TestdbNew";

            //    using (SqlCommand command = new SqlCommand(createDatabaseQuery, connection))
            //    {
            //        command.ExecuteNonQuery();
            //    }

            //    connection.Close();
            //}
            //Getdata("TestdbNew");
            CreateStoreProcedure("TestdbNew");
        }
        private void Getdata(string Database)
        {
            string connectionString = "Data Source=107.6.112.122;Initial Catalog=" + Database + ";User ID=sa;Password=Uspl@2021;MultipleActiveResultSets=True;Application Name=EntityFramework;Connection Timeout=10000";
            string scriptFilePath = "D:/Unilink/Working Project/ERP WORKING/ERP/Back Up/ERP SHALL/ERP Super admin/IMS/SiteDoc/retailerp.sql";
            string function = "D:/Unilink/Working Project/ERP WORKING/ERP/Back Up/ERP SHALL/ERP Super admin/IMS/SiteDoc/retailerp.sql";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string script = File.ReadAllText(scriptFilePath);
                using (SqlCommand command = new SqlCommand(script, connection))
                {
                    command.CommandTimeout = 600;
                    command.ExecuteNonQuery();
                }
                string functionfile = File.ReadAllText(scriptFilePath);
                using (SqlCommand command = new SqlCommand(functionfile, connection))
                {
                    command.CommandTimeout = 600;
                    command.ExecuteNonQuery();
                }

                connection.Close();
            }

            Console.WriteLine("Script executed successfully on the database.");
            Console.ReadLine();
        }
        private void CreateStoreProcedure(string Database)
        {
            string connectionString = "Data Source = 107.6.112.122; Initial Catalog = " + Database + "; User ID = sa; Password = Uspl@2021; MultipleActiveResultSets = True; Application Name = EntityFramework; Connection Timeout = 10000";
            //string sourceConnectionString = "Data Source = 107.6.112.122; Initial Catalog = RetailERPDb; User ID = sa; Password = Uspl@2021; MultipleActiveResultSets = True; Application Name = EntityFramework; Connection Timeout = 10000";
            //string connectionString = "Data Source=YourServer;Initial Catalog=YourDatabase;Integrated Security=True";
            string filePath = "D:/Unilink/Working Project/ERP WORKING/ERP/Back Up/ERP SHALL/ERP Super admin/IMS/SiteDoc/spscript.sql"; // Replace with the path to your SQL file

            string fileContent = File.ReadAllText(filePath);
            string[] procedureDefinitions = fileContent.Split(new[] { "GO" }, StringSplitOptions.RemoveEmptyEntries);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                foreach (string procedureDefinition in procedureDefinitions)
                {
                    SqlCommand command = new SqlCommand(procedureDefinition, connection);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}


