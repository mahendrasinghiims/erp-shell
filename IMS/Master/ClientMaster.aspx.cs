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
    public partial class ClientMaster : System.Web.UI.Page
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

                    sql = "SELECT ConsultantId,ConsultantName FROM [tbl_Consultant]  UNION SELECT '0','--Select--' FROM  [tbl_Consultant] ORDER BY [ConsultantName]";
                    DataTable dt=Query.ShowResult.FetchDataTable(sql);
                    if(dt.Rows.Count>0)
                    {
                        ddlconsultant.DataSource = dt;
                        ddlconsultant.DataTextField = "ConsultantName";
                        ddlconsultant.DataValueField = "ConsultantId";
                        ddlconsultant.DataBind();
                    }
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
            sql = "SELECT ClientID,ClientFirstName,ClientLastName,Education,IELTS,VisaType,VisaScheme,Charges,FinalCharges,ClientDiscount,DocFileName,C.ConsultantId,C.ConsultantName FROM[tbl_ClintAccountDetail] CL Left Join tbl_Consultant C on cl.ConsultantID = C.ConsultantID ORDER BY[ClientFirstName]";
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
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() != "" && txtLastName.Text.Trim() != "")
            {
                sql = "";
                sql = "SELECT ClientFirstName FROM [tbl_ClintAccountDetail] WHERE [ClientFirstName]='" + txtFirstName.Text.Trim() + "' AND ClientLastName ='" + txtLastName.Text + "'";
                ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lblMsg.Text = "Country \'" + txtFirstName.Text.Trim() + "\' is already exists...!";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Country \'" + txtFirstName.Text.Trim() + "\' is already exists...!');", true);
                        return;
                    }
                    ds.Dispose(); ds.Clear(); ds = null;
                }
                sql = "";
                sql = "INSERT INTO [tbl_ClintAccountDetail](ClientFirstName,ClientLastName,Education,IELTS,VisaType,VisaScheme,Charges,FinalCharges,ClientDiscount,ConsultantID) VALUES('" + txtFirstName.Text + "','" + txtLastName.Text.Trim() + "','" + txtEducation.Text + "','" + txtielts.Text + "','" + txtVisaType.Text + "','" + txtVisaScheme.Text + "','" + txtCharge.Text + "','" + txtFinalCharge.Text + "','" + txtDiscont.Text + "','"+ddlconsultant.SelectedValue+"')";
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
            Label lblCountId = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblClientID");
            Label lblClientFirstName = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblClientFirstName");
            Label lblClientLastName = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblClientLastName");
            Label lblEducation = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblEducation");
            Label lblIELTS = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblIELTS");
            Label lblVisaType = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblVisaType");
            Label lblVisaScheme = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblVisaScheme");
            Label lblCharges = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCharges");
            Label lblFinalCharges = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblFinalCharges");
            Label lblClientDiscount = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblClientDiscount");
            Label lblConsultantId = (Label)gvCountry.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblConsultantId");
            txtConsultantId.Text = lblCountId.Text;
            txtFirstName.Text = lblClientFirstName.Text;
            txtLastName.Text = lblClientLastName.Text;
            txtEducation.Text = lblEducation.Text;
            txtielts.Text = lblIELTS.Text;
            txtVisaType.Text = lblVisaType.Text;
            txtVisaScheme.Text = lblVisaScheme.Text;
            txtCharge.Text = lblCharges.Text;
            txtFinalCharge.Text = lblFinalCharges.Text;
            txtDiscont.Text = lblClientDiscount.Text;
            ddlconsultant.SelectedValue = lblConsultantId.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() != "" && txtLastName.Text.Trim() != "")
            {
                sql = "";
                sql = "UPDATE [tbl_ClintAccountDetail] SET [ClientFirstName]='" + txtFirstName.Text.Trim() + "',[ClientLastName]='" + txtLastName.Text.Trim() + "',[Education]='" + txtEducation.Text.Trim() + "' ,[IELTS]='" + txtielts.Text.Trim() + "',[VisaType]='" + txtVisaType.Text.Trim() + "',[VisaScheme]='" + txtVisaScheme.Text.Trim() + "',[Charges]='" + txtCharge.Text.Trim() + "',[FinalCharges]='" + txtFinalCharge.Text.Trim() + "',[ClientDiscount]='" + txtDiscont.Text.Trim() + "' WHERE [ClientID]='" + txtConsultantId.Text + "'";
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
            if (txtFirstName.Text.Trim() != "" && txtLastName.Text.Trim() != "")
            {

                sql = "";
                sql = "DELETE FROM [tbl_ClintAccountDetail] WHERE [ClientID]='" + txtConsultantId.Text + "'";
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