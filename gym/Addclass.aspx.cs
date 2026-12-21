using System;
using System.Data.OleDb;

namespace gym
{
    public partial class AddClass : System.Web.UI.Page
    {
        string connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\GymDB.accdb;Persist Security Info=False;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
            }
            if (!IsPostBack)
            {
                LoadTrainers();
            }
        }

        private void LoadTrainers()
        {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string query = "SELECT TrainerID, FullName FROM Trainers";
            OleDbCommand cmd = new OleDbCommand(query, conn);
            OleDbDataReader reader = cmd.ExecuteReader();
            ddlTrainer.DataSource = reader;
            ddlTrainer.DataTextField = "FullName";
            ddlTrainer.DataValueField = "TrainerID";
            ddlTrainer.DataBind();
            reader.Close();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtClassName.Text.Trim() == "" || txtClassDate.Text.Trim() == "" ||
                txtClassTime.Text.Trim() == "" || txtCapacity.Text.Trim() == "")
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "❌ Please fill in all fields.";
                return;
            }

            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string query = "INSERT INTO Classes (ClassName, ClassDate, ClassTime, Capacity, TrainerID) " +
                           "VALUES (?, ?, ?, ?, ?)";
            OleDbCommand cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("?", txtClassName.Text.Trim());
            cmd.Parameters.AddWithValue("?", Convert.ToDateTime(txtClassDate.Text));
            cmd.Parameters.AddWithValue("?", txtClassTime.Text.Trim());
            cmd.Parameters.AddWithValue("?", Convert.ToInt32(txtCapacity.Text));
            cmd.Parameters.AddWithValue("?", Convert.ToInt32(ddlTrainer.SelectedValue));

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "✅ Class added successfully!";
                txtClassName.Text = "";
                txtClassDate.Text = "";
                txtClassTime.Text = "";
                txtCapacity.Text = "";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "❌ Failed to add class.";
            }
        }
    }
}