using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace CarsonPersonalDatabase
{
    public partial class Form1 : Form
    {
        private CarsonPersonal1DataSetTableAdapters.EmployeeTableAdapter employeeTableAdapter =
            new CarsonPersonal1DataSetTableAdapters.EmployeeTableAdapter();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Load data into the 'personnelDataSet.Employee' table.
            employeeTableAdapter.Fill(carsonPersonal1DataSet.Employee);
            dataGridView1.DataSource = carsonPersonal1DataSet.Employee;
        }

        private void Highbtn_Click(object sender, EventArgs e)
        {
            decimal maxPay = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[3].Value != null && row.Cells[3].Value != DBNull.Value)
                {
                    decimal pay = Convert.ToDecimal(row.Cells[3].Value);
                    if (pay > maxPay)
                        maxPay = pay;
                }
            }
            MessageBox.Show($"Highest Pay Rate: {maxPay:C}");
        }

        private void Lowbtn_Click(object sender, EventArgs e)
        {
            decimal minPay = decimal.MaxValue;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[3].Value != null && row.Cells[3].Value != DBNull.Value)
                {
                    decimal pay = Convert.ToDecimal(row.Cells[3].Value);
                    if (pay < minPay)
                        minPay = pay;
                }
            }
            MessageBox.Show($"Lowest Pay Rate: {minPay:C}");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional: handle cell clicks
        }

        private void Exitbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'carsonPersonal1DataSet.Employee' table. You can move, or remove it, as needed.
            this.employeeTableAdapter1.Fill(this.carsonPersonal1DataSet.Employee);

        }

        private void employeeBindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}
