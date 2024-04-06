using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Data_Access;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.Master
{
    public partial class Consultant : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    gvbind();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
            }
        }

        void gvbind()
        {
            sql = "";
            sql = "SELECT MAX([ConsultantId])+1 AS SId FROM [tbl_Consultant]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtConsultantId.Text = DataReader[0].ToString();
                }
                else
                {
                    txtConsultantId.Text = "1";
                }
                DataReader.Close();
            }
            else
            {
                txtConsultantId.Text = "1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            sql = "";
            sql = "SELECT [ConsultantId],[ConsultantName] FROM [tbl_Consultant] ORDER BY [ConsultantName]";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvCountry.DataSource = dt;
                gvCountry.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
            }
            else
            {
                gvCountry.DataSource = gvCountry.EmptyDataText;
                gvCountry.DataBind();
            }
            
            txtCountryNm.Text = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtConsultantId.Text.Trim() != "" && txtCountryNm.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT [ConsultantName] FROM [tbl_Consultant] WHERE [ConsultantName]='" + txtCountryNm.Text.Trim() + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Country \'" + txtCountryNm.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Country \'" + txtCountryNm.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_Consultant]([ConsultantId],[ConsultantName]) VALUES('" + txtConsultantId.Text + "','" + txtCountryNm.Text.Trim().Replace("'", "''") + "')";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Saved Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Saving...!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                    return;
                }
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }

        }

        protected void gvCountry_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblCountId = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCountId");
            Label lblCountNm = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCountNm");
            txtConsultantId.Text = lblCountId.Text;
            txtCountryNm.Text = lblCountNm.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtConsultantId.Text.Trim() != "" && txtCountryNm.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [tbl_Consultant] SET [ConsultantName]='" + txtCountryNm.Text.Trim().Replace("'", "''") + "' WHERE [ConsultantId]='" + txtConsultantId.Text + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Updated Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Updated Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Updating...!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Updating...!');", true);
                    return;
                }
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }
        }
        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (txtConsultantId.Text.Trim() != "" && txtCountryNm.Text.Trim() != "")
            {
                
                sql = "";
                sql = "DELETE FROM [tbl_Consultant] WHERE [ConsultantId]='" + txtConsultantId.Text + "'";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    lblMsg.Text = "Deleted Successfully.";
                    gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deleted Successfully.');", true);
                }
                else
                {
                    lblMsg.Text = "Error In Deleting...!";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deleting...!');", true);
                    return;
                }
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }
        }
    }
}