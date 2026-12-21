using System;
using System.Data.OleDb;
using System.Web.UI.WebControls;

namespace gym
{
    public partial class AdminClasses : System.Web.UI.Page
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
                LoadClasses();
            }
        }

        private void LoadClasses()
        {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string query = "SELECT Classes.ClassID, " + "Classes.ClassName, " +
                           "Classes.ClassDate, " + "Classes.ClassTime, " +
                           "Classes.Capacity, " + "Trainers.FullName " +
                           "FROM Classes " + "INNER JOIN Trainers " +
                           "ON Classes.TrainerID = Trainers.TrainerID " +
                           "ORDER BY Classes.ClassDate";
            OleDbCommand cmd = new OleDbCommand(query, conn);
            OleDbDataReader reader = cmd.ExecuteReader();
            gvClasses.DataSource = reader;
            gvClasses.DataBind();
            reader.Close();
        }

        protected void gvClasses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteClass")
            {
                int classID = Convert.ToInt32(e.CommandArgument);

                OleDbConnection conn = new OleDbConnection(connStr);
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Enrollments WHERE [ClassID]=?";
                OleDbCommand checkCmd = new OleDbCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("?", classID);
                int enrolled = (int)checkCmd.ExecuteScalar();

                if (enrolled > 0)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "❌ Cannot delete a class that already has bookings.";
                }
                else
                {
                    string deleteQuery = "DELETE FROM Classes WHERE [ClassID]=?";
                    OleDbCommand deleteCmd = new OleDbCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("?", classID);
                    int rows = deleteCmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "✅ Class deleted successfully!";
                    }
                    else
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text = "❌ Delete failed.";
                    }
                }

                LoadClasses();
            }
        }
    }
}