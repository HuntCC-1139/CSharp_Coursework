using System.Windows.Forms;

namespace Lab15ShiftSupervisorClass_CarsonHunt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          

        }

        private void btnShowInfo_Click_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear(); // Clear previous results meaning u cant stack results

            ShiftSupervisor supervisor = new ShiftSupervisor("John Doe", 102, 60000, 5000);
            supervisor.DisplayInfo(richTextBox1);
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
// Base Class
public class Employee
{
    public string Name { get; set; }
    public int EmployeeNumber { get; set; }

    public Employee(string name, int employeeNumber)
    {
        Name = name;
        EmployeeNumber = employeeNumber;
    }

    //Display employee info
    public virtual void DisplayInfo(RichTextBox richTextBox1)
    {
        
        richTextBox1.AppendText($"Employee Name: {Name} \n");
        richTextBox1.AppendText($"Employee Number: {EmployeeNumber} \n");
    }
}

// Derived class
public class ShiftSupervisor : Employee
{
    public double AnnualSalary { get; set; }
    public double AnnualProductionBonus { get; set; }

    public ShiftSupervisor(string name, int employeeNumber, double annualSalary, double annualProductionBonus)
        : base(name, employeeNumber)
    {
        AnnualSalary = annualSalary;
        AnnualProductionBonus = annualProductionBonus;
    }

    //display Supervisor infor
    public override void DisplayInfo(RichTextBox richTextBox1)
    {
        base.DisplayInfo(richTextBox1);


        richTextBox1.AppendText($"Annual Salary: ${AnnualSalary:F2}  \n");
        richTextBox1.AppendText($"Annual Production Bonus: ${AnnualProductionBonus:F2}  \n");
    }
}

