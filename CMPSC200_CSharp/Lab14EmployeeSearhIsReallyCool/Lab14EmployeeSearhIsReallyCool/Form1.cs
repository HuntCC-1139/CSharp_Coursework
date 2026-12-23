using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab14EmployeeSearhIsReallyCool
{
    public partial class Form1 : Form
    {
        // Connection string to your database
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\CarsonPersonalData.mdf;Integrated Security=True";

        public Form1()
        {

            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           

            LoadAllEmployees();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Searchbtn_Click(object sender, EventArgs e)
        {
            //Trim for removing spaces and Toupper for not worrying about case sensitive 
            string name = textBox1.Text.Trim();
            string Capital = textBox1.Text.ToUpper();

            //connection to the SQL Server database using the connection string
            using (SqlConnection conn = new SqlConnection(connectionString))
            {   // SQL query using a "WHERE" clause to find matches on the "name" column
                string query = "SELECT * FROM Employee WHERE Name LIKE @name";

                //SqlDataAdapter to run the query and fetch the results
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                //Adds a parameter to prevent SQL injection and insert the user's input
                // the "%" symbols allow partial matches before and after the entered name
                adapter.SelectCommand.Parameters.AddWithValue("@name", "%" + name + "%");

                // Create a table in memory to hold the results
                DataTable table = new DataTable();
                // Fill the DataTable with the query results
                adapter.Fill(table);
                //Binds the results to the DataGridView so the results are visable to user
                dataGridView1.DataSource = table; 

            }
        }
    
    private void LoadAllEmployees()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Employee";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
            }
        }

        private void extbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
