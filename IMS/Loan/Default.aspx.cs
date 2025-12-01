using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;

namespace IMS.Loan
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                               
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SwiftIMS"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Insert Person
                    string personQuery = @"INSERT INTO Person (MothersName, PersonalEmail, OfficialEmail, Amount, Tenure, 
                        TotalJobExperience, PresentCompanyExperience, AccountNumber, NumberOfDependents, 
                        YearsAtHome, HomeLandmark, AlternateContactNumber)
                        VALUES (@MothersName, @PersonalEmail, @OfficialEmail, @Amount, @Tenure, 
                        @TotalJobExperience, @PresentCompanyExperience, @AccountNumber, @NumberOfDependents, 
                        @YearsAtHome, @HomeLandmark, @AlternateContactNumber);
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand personCmd = new SqlCommand(personQuery, conn);
                    personCmd.Parameters.AddWithValue("@MothersName", txtMothersName.Text);
                    personCmd.Parameters.AddWithValue("@PersonalEmail", txtPersonalEmail.Text);
                    personCmd.Parameters.AddWithValue("@OfficialEmail", txtOfficialEmail.Text);
                    personCmd.Parameters.AddWithValue("@Amount", Convert.ToDecimal(txtAmount.Text));
                    personCmd.Parameters.AddWithValue("@Tenure", Convert.ToInt32(txtTenure.Text));
                    personCmd.Parameters.AddWithValue("@TotalJobExperience", Convert.ToDecimal(txtTotalExp.Text));
                    personCmd.Parameters.AddWithValue("@PresentCompanyExperience", Convert.ToDecimal(txtCompanyExp.Text));
                    personCmd.Parameters.AddWithValue("@AccountNumber", txtAccountNumber.Text);
                    personCmd.Parameters.AddWithValue("@NumberOfDependents", Convert.ToInt32(txtDependents.Text));
                    personCmd.Parameters.AddWithValue("@YearsAtHome", txtYearsAtHome.Text);
                    personCmd.Parameters.AddWithValue("@HomeLandmark", txtHomeLandmark.Text);
                    personCmd.Parameters.AddWithValue("@AlternateContactNumber", txtAlternateContact.Text);

                    int personId = Convert.ToInt32(personCmd.ExecuteScalar());

                    // Insert Spouse
                    string spouseQuery = @"INSERT INTO Spouse (PersonId, Name, DOB, Occupation, MonthlySalary)
                        VALUES (@PersonId, @Name, @DOB, @Occupation, @MonthlySalary)";

                    SqlCommand spouseCmd = new SqlCommand(spouseQuery, conn);
                    spouseCmd.Parameters.AddWithValue("@PersonId", personId);
                    spouseCmd.Parameters.AddWithValue("@Name", txtSpouseName.Text);
                    spouseCmd.Parameters.AddWithValue("@DOB", Convert.ToDateTime(txtSpouseDOB.Text));
                    spouseCmd.Parameters.AddWithValue("@Occupation", txtSpouseOccupation.Text);
                    spouseCmd.Parameters.AddWithValue("@MonthlySalary", Convert.ToDecimal(txtSpouseSalary.Text));
                    spouseCmd.ExecuteNonQuery();

                    // Insert Company
                    string companyQuery = @"INSERT INTO Company (PersonId, CompanyName, CompanyAddress, CompanyLandmark)
                        VALUES (@PersonId, @CompanyName, @CompanyAddress, @CompanyLandmark)";

                    SqlCommand companyCmd = new SqlCommand(companyQuery, conn);
                    companyCmd.Parameters.AddWithValue("@PersonId", personId);
                    companyCmd.Parameters.AddWithValue("@CompanyName", txtCompanyName.Text);
                    companyCmd.Parameters.AddWithValue("@CompanyAddress", txtCompanyAddress.Text);
                    companyCmd.Parameters.AddWithValue("@CompanyLandmark", txtCompanyLandmark.Text);
                    companyCmd.ExecuteNonQuery();

                    // Insert References (if provided)
                    if (!string.IsNullOrEmpty(txtRef1Name.Text))
                    {
                        string refQuery = @"INSERT INTO Reference (PersonId, Name, ContactNumber, Address)
                            VALUES (@PersonId, @Name, @ContactNumber, @Address)";

                        SqlCommand refCmd = new SqlCommand(refQuery, conn);
                        refCmd.Parameters.AddWithValue("@PersonId", personId);
                        refCmd.Parameters.AddWithValue("@Name", txtRef1Name.Text);
                        refCmd.Parameters.AddWithValue("@ContactNumber", txtRef1Contact.Text);
                        refCmd.Parameters.AddWithValue("@Address", txtRef1Address.Text);
                        refCmd.ExecuteNonQuery();
                    }

                    if (!string.IsNullOrEmpty(txtRef2Name.Text))
                    {
                        string refQuery = @"INSERT INTO Reference (PersonId, Name, ContactNumber, Address)
                            VALUES (@PersonId, @Name, @ContactNumber, @Address)";

                        SqlCommand refCmd = new SqlCommand(refQuery, conn);
                        refCmd.Parameters.AddWithValue("@PersonId", personId);
                        refCmd.Parameters.AddWithValue("@Name", txtRef2Name.Text);
                        refCmd.Parameters.AddWithValue("@ContactNumber", txtRef2Contact.Text);
                        refCmd.Parameters.AddWithValue("@Address", txtRef2Address.Text);
                        refCmd.ExecuteNonQuery();
                    }

                    lblMessage.Text = "Data saved successfully!";
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }
}