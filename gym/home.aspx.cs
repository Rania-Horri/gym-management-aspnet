using System;
using System.Data.OleDb;

namespace gym
{
    public partial class Home : System.Web.UI.Page
    {
        string connStr =@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\GymDB.accdb;Persist Security Info=False;";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
            }
            if (!IsPostBack)
            {
                LoadUserData();
            }
        }

        private void LoadUserData()
        {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string query ="SELECT FullName FROM Users WHERE UserID=?";
            OleDbCommand cmd =new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("?", Session["UserID"]);
            OleDbDataReader reader =cmd.ExecuteReader();
            if (reader.Read())
            {
                lblName.Text =reader["FullName"].ToString();
            }
            reader.Close();
        }
    }
}