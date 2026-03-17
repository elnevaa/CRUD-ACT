using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp23
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            //get user and pass from the txt, trim to remove extra spaces
            string username = txtUser.Text.Trim();
            string password = txtpass.Text.Trim();

            //check if user/pass is empty
            if (username == " " || password == " ")
            {
                MessageBox.Show("PLEASE ENTER USERNAME AND PASSWORD!");
                return; //stops the program
            }

            //call db connection string,ung kinopy na mahaba
            DBConnect db = new DBConnect();

            try
            {
                //main code, open database connection
                db.Open();
                //declare sql query to count matching user and pass
                string query = "SELECT COUNT(*) FROM users WHERE username = @username AND password = @password";
                //create mysql command, cmd can be changed
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameters to prevent sql injection, for security lang to (hacker or script)
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                //execute query and get results
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 1)
                {
                    //if 1 record found, login success
                    MessageBox.Show("LOG IN SUCCESSFUL!");
                    //open dashboard
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }

                else
                {
                    //no macth found
                    MessageBox.Show("INVALID USERNAME OR PASSWORD.");
                }

            }

            catch (Exception ex) 
            {
                //pag may error lang gumagawa, siya nagsasabi thru msgbox
                MessageBox.Show(ex.Message);
            }

            finally 
            {
                //close kahit may error
                db.Close(); 
            }
        }
    }
}
