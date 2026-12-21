using System;
using System.Data.OleDb;
using System.Web.UI.WebControls;

namespace gym
{
    public partial class MyBookings : System.Web.UI.Page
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
                LoadBookings();
            }
        }

        private void LoadBookings()
        {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string query = "SELECT Enrollments.EnrollmentID, " + "Classes.ClassName, " +
                           "Classes.ClassDate, " + "Classes.ClassTime, " +
                           "Trainers.FullName " +
                           "FROM (Enrollments " +
                           "INNER JOIN Classes ON Enrollments.ClassID = Classes.ClassID) " +
                           "INNER JOIN Trainers ON Classes.TrainerID = Trainers.TrainerID " +
                           "WHERE Enrollments.UserID=? " +
                           "ORDER BY Classes.ClassDate";
            OleDbCommand cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("?", Convert.ToInt32(Session["UserID"]));
            OleDbDataReader reader = cmd.ExecuteReader();
            gvBookings.DataSource = reader;
            gvBookings.DataBind();
            reader.Close();
        }

        protected void gvBookings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CancelBooking")
            {
                int enrollmentID = Convert.ToInt32(e.CommandArgument);

                OleDbConnection conn = new OleDbConnection(connStr);
                conn.Open();
                string query = "DELETE FROM Enrollments WHERE [EnrollmentID]=? AND [UserID]=?";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.Parameters.AddWithValue("?", enrollmentID);
                cmd.Parameters.AddWithValue("?", Convert.ToInt32(Session["UserID"]));
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "✅ Booking cancelled.";
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "❌ Cancellation failed.";
                }

                LoadBookings();
            }
        }
    }
}