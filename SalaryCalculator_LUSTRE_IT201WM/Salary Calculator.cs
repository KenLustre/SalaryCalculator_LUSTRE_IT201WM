using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalaryCalculator_LUSTRE_IT201WM
{
    public partial class Salary_Calculator : Form
    {
        public Salary_Calculator()
        {
            InitializeComponent();
        }

        public void txtHours_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void Salary_Calculator_Load(object sender, EventArgs e)
        {
            txtSalary.ReadOnly = true;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void Clear_Click(object sender, EventArgs e)
        {
            txtHours.Clear();
            txtRate.Clear();
            txtSalary.Clear();
        }

        private void lblHours_Click_1(object sender, EventArgs e)
        {

        }

        private void lblRate_Click(object sender, EventArgs e)
        {

        }

        public void txtSalary_TextChanged(object sender, EventArgs e)
        {
            txtSalary.ReadOnly = true;
       
                
                
            
        }

        private void txtRate_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSalary_Click(object sender, EventArgs e)
        {

        }

        public void btnCompute_Click(object sender, EventArgs e)
        {
            double Hours, Rate, Salary;
            Hours = Convert.ToDouble(txtHours.Text);
            Rate = Convert.ToDouble(txtRate.Text);
            Salary = Hours * Rate;
            txtSalary.Text = Salary.ToString("N");

        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
