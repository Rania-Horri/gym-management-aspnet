using System;
using System.Data.OleDb;

namespace gym
{
    public partial class BookClass : System.Web.UI.Page
    {
        string connStr =@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\GymDB.accdb;Persist Security Info=False;";
        int classID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx");
            }
            if (Request.QueryString["ClassID"] != null)
            {
                classID =Convert.ToInt32(Request.QueryString["ClassID"]);
            }
            else
            {
                Response.Redirect("Classes.aspx");
            }
            if (!IsPostBack)
            {
                LoadClassDetails();
            }
        }

        private void LoadClassDetails()
        {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string query ="SELECT Classes.ClassName, " +"Classes.ClassDate, " +"Classes.ClassTime, " +"Classes.Capacity, " +"Trainers.FullName " +"FROM Classes " +"INNER JOIN Trainers " +"ON Classes.TrainerID = Trainers.TrainerID " +"WHERE ClassID=?";
            OleDbCommand cmd =new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("?", classID);
            OleDbDataReader reader =cmd.ExecuteReader();
            if (reader.Read())
            {
                lblClassName.Text =reader["ClassName"].ToString();
                lblTrainer.Text =reader["FullName"].ToString();
                lblDate.Text =Convert.ToDateTime(reader["ClassDate"]).ToShortDateString();
                lblTime.Text =reader["ClassTime"].ToString();
                lblCapacity.Text =reader["Capacity"].ToString();
            }
            reader.Close();           
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string checkQuery ="SELECT COUNT(*) FROM Enrollments " +"WHERE [UserID]=? AND [ClassID]=?";
            OleDbCommand checkCmd =new OleDbCommand(checkQuery, conn);
            checkCmd.Parameters.AddWithValue("?", Convert.ToInt32(Session["UserID"]));
            checkCmd.Parameters.AddWithValue("?", classID);
            int exists =(int)checkCmd.ExecuteScalar();
            if (exists > 0)
            {
                 lblMessage.ForeColor =System.Drawing.Color.Red;
                 lblMessage.Text ="❌ You already booked this class.";
                 return;
            }
            string capacityQuery ="SELECT Capacity FROM Classes " +"WHERE [ClassID]=?";
            OleDbCommand capCmd =new OleDbCommand(capacityQuery, conn);
            capCmd.Parameters.AddWithValue("?", classID);
            int capacity =Convert.ToInt32(capCmd.ExecuteScalar());
            string countQuery ="SELECT COUNT(*) FROM Enrollments " +"WHERE [ClassID]=?";
            OleDbCommand countCmd =new OleDbCommand(countQuery, conn);
            countCmd.Parameters.AddWithValue("?", classID);
            int booked =(int)countCmd.ExecuteScalar();
            if (booked >= capacity)
            {
                 lblMessage.ForeColor =System.Drawing.Color.Red;
                 lblMessage.Text ="❌ Class is full.";
                 return;
            }
            string insertQuery ="INSERT INTO Enrollments ([UserID],[ClassID],[EnrollmentDate]) " +"VALUES (" + Session["UserID"] + "," + classID + ",#" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") + "#)";
            OleDbCommand insertCmd =new OleDbCommand(insertQuery, conn);
            insertCmd.Parameters.AddWithValue("?", Convert.ToInt32(Session["UserID"]));
            insertCmd.Parameters.AddWithValue("?",classID);
            insertCmd.Parameters.AddWithValue("?", DateTime.Now);
            int rows =insertCmd.ExecuteNonQuery();
            if (rows > 0)
            {
                lblMessage.ForeColor =System.Drawing.Color.Green;
                lblMessage.Text ="✅ Booking successful!";
            }
            else
            {
                lblMessage.ForeColor =System.Drawing.Color.Red;
                lblMessage.Text ="❌ Booking failed.";
            }           
        }
    }
}