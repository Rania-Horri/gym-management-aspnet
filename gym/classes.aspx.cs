using System;
using System.Data;
using System.Data.OleDb;

namespace gym
{
    public partial class Classes : System.Web.UI.Page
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
                LoadClasses();
            }
        }

        private void LoadClasses()
        {
            OleDbConnection conn = new OleDbConnection(connStr);
            conn.Open();
            string query ="SELECT Classes.ClassID, " +"Classes.ClassName, " +"Classes.ClassDate, " +"Classes.ClassTime, " +"Classes.Capacity, " +"Trainers.FullName " +"FROM Classes " +"INNER JOIN Trainers " +"ON Classes.TrainerID = Trainers.TrainerID";
            OleDbDataAdapter da =new OleDbDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gvClasses.DataSource = dt;
            gvClasses.DataBind();               
            
        }
    }
}