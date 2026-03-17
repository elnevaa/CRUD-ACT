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
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void RegisterStudent_Load(object sender, EventArgs e) 
        {
            cmbcourse.Items.AddRange(new string[] { "BSOA", "HM", "ACT" });
            cmbsec.Items.AddRange(new string[] { "1A", "1B", "1C" , "1D" });

            //optional
            cmbcourse.SelectedIndex = -1;
            cmbsec.SelectedIndex = -1;
        }
        
        private void btnSave_Click(object sender, EventArgs e)
        {
            //declare inputs
            string firstname = txtfname.Text.Trim();
            string lastname = txtlname.Text.Trim();
            string course = cmbcourse.SelectedItem?.ToString();
            string sec = cmbsec.SelectedItem?.ToString();
            int age;

            //validate inputs
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(sec))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            //validate input age
            if (!int.TryParse(txtAge.Text.Trim(),out age)) 
            {
                MessageBox.Show("Please enter a valid age");
                return;
            }

            //call connection db
            DBConnect db = new DBConnect();

            try 
            {
                db.Open();

                string query = "INSERT INTO students (firstname, lastname, course, section, age)" +
                    "VALUES (@firstname, @lastname, @course, @section, @age)";

                //create command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //parameters
                cmd.Parameters.AddWithValue("@firstname", firstname);
                cmd.Parameters.AddWithValue("@lastname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", sec);
                cmd.Parameters.AddWithValue("@age", age);

                //execute command
                cmd.ExecuteNonQuery();

                MessageBox.Show("Student added successfully!");

                //clear fields to make new after save
                txtfname.Clear();
                txtlname.Clear();
                txtAge.Clear();
                cmbcourse.SelectedIndex = -1;
                cmbsec.SelectedIndex = -1;

            }

            catch (Exception Ex)
            {
                MessageBox.Show("Error: " + Ex.Message);
            }

            finally
            {
                db.Close();
            }

        }
    }
}