using System;
using System.Data.OleDb;

namespace gym
{
    public partial class register : System.Web.UI.Page
    {
        string connStr =@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\GymDB.accdb;Persist Security Info=False;";
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();           
            try
            {
                OleDbConnection conn = new OleDbConnection(connStr);
                conn.Open();
                string checkQuery ="SELECT COUNT(*) FROM Users WHERE Email=?";
                OleDbCommand checkCmd =new OleDbCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("?", email);
                int count =(int)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    lblMessage.CssClass = "error";
                    lblMessage.Text ="❌ Email already exists!";
                    return;
                }
                string insertQuery ="INSERT INTO Users " +"(FullName, Email, [Password], Role) " +"VALUES (?,?,?,?)";
                OleDbCommand cmd =new OleDbCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("?", fullName);
                cmd.Parameters.AddWithValue("?", email);
                cmd.Parameters.AddWithValue("?", password);
                cmd.Parameters.AddWithValue("?", "Member");
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                     lblMessage.CssClass = "success";
                     lblMessage.Text ="✅ Registration successful!";
                     Response.Redirect("login.aspx");
                }
                else
                {
                     lblMessage.CssClass = "error";
                     lblMessage.Text ="❌ Registration failed!";
                }               
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "error";
                lblMessage.Text ="Database Error: " + ex.Message;
            }
        }
    }
}