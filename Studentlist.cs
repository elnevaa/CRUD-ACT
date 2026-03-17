using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace WinFormsApp23
{
    public partial class Studentlist : Form
    {
        public Studentlist()
        {
            InitializeComponent();
        }

        private void Studentlist_Load(object sender, EventArgs e)
        {
            LoadStudents();

            cmbcourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cmbsec.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });

            //optional
            cmbcourse.SelectedIndex = -1;
            cmbsec.SelectedIndex = -1;
        }

        private void LoadStudents()
        {
            string search = txtsearch.Text.Trim();

            //create new database connection
            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                //sql query to select * cols w/ search
                string query = @"SELECT id, firstname, lastname, course, section, age 
                FROM students 
                WHERE firstname LIKE @search OR lastname LIKE @search OR course LIKE @search
                OR section LIKE @search";

                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //add wildcards for partial search
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                //data adapter used to fill dataTable w/ the query requets
                MySql.Data.MySqlClient.MySqlDataAdapter adapter =
                    new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);

                //create dataTable to store query requets
                System.Data.DataTable table = new System.Data.DataTable();

                //fill dataTable w/ data from database
                adapter.Fill(table);

                //bind dataTable to dataGridview to see data
                dgv1.DataSource = table;

                //change col headers to be readable
                dgv1.Columns["id"].HeaderText = "Student ID";
                dgv1.Columns["firstname"].HeaderText = "First Name";
                dgv1.Columns["lastname"].HeaderText = "Last Name";
                dgv1.Columns["course"].HeaderText = "Course";
                dgv1.Columns["section"].HeaderText = "Section";
                dgv1.Columns["age"].HeaderText = "Age";

                //dispose command and adapter to free resource
                adapter.Dispose();
                cmd.Dispose();

            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            finally
            {
                db.Close();
            }
        }

        private void dgv1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //prevent error when clicking header
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv1.Rows[e.RowIndex];

                //transfer values
                txtid.Text = row.Cells["id"].Value.ToString();
                txtfname.Text = row.Cells["firstname"].Value.ToString();
                txtlname.Text = row.Cells["lastname"].Value.ToString();
                cmbcourse.Text = row.Cells["course"].Value.ToString();
                cmbsec.Text = row.Cells["section"].Value.ToString();
                txtAge.Text = row.Cells["age"].Value.ToString();

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //declare inputs
            string firstname = txtfname.Text;
            string lastname = txtlname.Text;
            string course = cmbcourse.SelectedItem?.ToString();
            string section = cmbsec.SelectedItem?.ToString();
            int age;
            int id;

            //validate ID
            if (!int.TryParse(txtid.Text.Trim(), out id))
            {
                MessageBox.Show("Please click record to update.");
                return;
            }

            //validate inputs
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            //validate age
            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter valid age.");
                return;
            }

            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = @"UPDATE students
                SET firstname = @firstname,
                    lastname = @lastname, 
                    course = @course, 
                    section = @section,
                    age = @age
                WHERE id = @id";

                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection))
                {
                    cmd.Parameters.AddWithValue("@id", txtid.Text);
                    cmd.Parameters.AddWithValue("@firstname", txtfname.Text);
                    cmd.Parameters.AddWithValue("@lastname", txtlname.Text);
                    cmd.Parameters.AddWithValue("@course", cmbcourse.Text);
                    cmd.Parameters.AddWithValue("@section", cmbsec.Text);
                    cmd.Parameters.AddWithValue("@age", txtAge.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record updated successfully!");

                //clear * fields
                txtid.Clear();
                txtfname.Clear();
                txtlname.Clear();
                cmbcourse.SelectedIndex = -1;
                cmbsec.SelectedIndex = -1;
                txtAge.Clear();
                LoadStudents();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            finally
            {
                db.Close();
            }
        }

        private void btndelte_Click(object sender, EventArgs e)
        {
            //delete
            int id;

            //validate id
            if (!int.TryParse(txtid.Text.Trim(), out id))
            {
                MessageBox.Show("Please select student first.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                return;
            }

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "DELETE FROM students WHERE id=@id";

                MySql.Data.MySqlClient.MySqlCommand cmd =
                   new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
                cmd.Dispose();

                MessageBox.Show("Students delete successfully!");

                //Clear fields and refresh
                txtid.Clear();
                txtfname.Clear();
                txtlname.Clear();
                cmbcourse.SelectedIndex = -1;
                cmbsec.SelectedIndex = -1;
                txtAge.Clear();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
            finally
            {
                db.Close();
            }


        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void lblfname_Click(object sender, EventArgs e)
        {

        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            
        }
    }
}
