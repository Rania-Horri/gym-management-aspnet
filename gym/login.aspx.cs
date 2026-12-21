using System;
using System.Data.OleDb;

namespace gym
{
    public partial class login : System.Web.UI.Page
    {
        string connStr =@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\GymDB.accdb;Persist Security Info=False;";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.Cookies["UserEmail"] != null)
            {
                txtEmail.Text = Request.Cookies["UserEmail"].Value;
                chkRemember.Checked = true;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string query ="SELECT UserID, [Password], Role " +"FROM Users WHERE Email=?";
            OleDbCommand cmd =new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("?", email);
            OleDbDataReader reader =cmd.ExecuteReader();
            if (reader.Read())
            {
                 string dbPass =reader["Password"].ToString();
                 string role =reader["Role"].ToString();
                 if (password == dbPass)
                 {                           
                      Session["UserID"] =reader["UserID"].ToString();
                      Session["Role"] = role;
                      Session["Email"] = email;                           
                      if (chkRemember.Checked)
                      {
                          Response.Cookies["UserEmail"].Value =email;
                          Response.Cookies["UserEmail"].Expires =DateTime.Now.AddDays(7);
                      }
                      else
                      {
                          Response.Cookies["UserEmail"].Expires =DateTime.Now.AddDays(-1);
                      }
                      reader.Close();                            
                      if (role == "Admin")
                      {
                         Response.Redirect("AdminClasses.aspx");
                      }
                      else
                      {
                          Response.Redirect("Home.aspx");
                      }
                 }
                 else
                 {
                      lblMessage.Text ="❌ Wrong password!";
                 }
            }
            else
            {
                 lblMessage.Text ="❌ User not found!";
            }
            reader.Close();
        }
    }
           
}
    