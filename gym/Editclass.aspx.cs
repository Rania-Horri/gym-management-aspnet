using System;
using System.Data.OleDb;

namespace gym
{
    public partial class EditClass : System.Web.UI.Page
    {
        string connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\GymDB.accdb;Persist Security Info=False;";
        int classID;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
            }
            if (Request.QueryString["ClassID"] != null)
            {
                classID = Convert.ToInt32(Request.QueryString["ClassID"]);
            }
            else
            {
                Response.Redirect("AdminClasses.aspx");
            }
            if (!IsPostBack)
            {
                LoadTrainers();
                LoadClassDetails();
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

        private void LoadClassDetails()
        {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string query = "SELECT ClassName, ClassDate, ClassTime, Capacity, TrainerID " +
                           "FROM Classes WHERE ClassID=?";
            OleDbCommand cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("?", classID);
            OleDbDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtClassName.Text = reader["ClassName"].ToString();
                txtClassDate.Text = Convert.ToDateTime(reader["ClassDate"]).ToString("yyyy-MM-dd");
                txtClassTime.Text = reader["ClassTime"].ToString();
                txtCapacity.Text = reader["Capacity"].ToString();
                ddlTrainer.SelectedValue = reader["TrainerID"].ToString();
            }
            reader.Close();
        }

        protected void btnSave_Click(object sender, EventArgs e)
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
            string query = "UPDATE Classes SET ClassName=?, ClassDate=?, ClassTime=?, Capacity=?, TrainerID=? " +
                           "WHERE ClassID=?";
            OleDbCommand cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("?", txtClassName.Text.Trim());
            cmd.Parameters.AddWithValue("?", Convert.ToDateTime(txtClassDate.Text));
            cmd.Parameters.AddWithValue("?", txtClassTime.Text.Trim());
            cmd.Parameters.AddWithValue("?", Convert.ToInt32(txtCapacity.Text));
            cmd.Parameters.AddWithValue("?", Convert.ToInt32(ddlTrainer.SelectedValue));
            cmd.Parameters.AddWithValue("?", classID);

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "✅ Class updated successfully!";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "❌ Update failed.";
            }
        }
    }
}