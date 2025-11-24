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

namespace VPLab1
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

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            int empId = Convert.ToInt32(TxtId.Text);
            string empName = TxtName.Text;
            string empCnic = TxtCNIC.Text;
            string empMs = TxtMs.Text;
            int empAge = Convert.ToInt32(TxtAge.Text);
            string empGedner = TxtGender.Text;
            SqlConnection Conn = new SqlConnection(@"Data Source = DESKTOP-8BL3MIG\SQLEXPRESS; Initial Catalog = VPLab; Integrated Security = true;");
            string insertQry = "insert into emp values ('" + empId + "','" + empName + "','" + empCnic +  "','" + empMs + "','" + empAge+ "','"+empGedner+"')";
            Conn.Open();
            SqlCommand cmd = new SqlCommand(insertQry, Conn);
            int res=cmd.ExecuteNonQuery();
            if (res>0)
            {
                MessageBox.Show("Save Succesfully");
                TxtId.Clear();
                TxtName.Clear();
                TxtCNIC.Clear();
                TxtMs.Clear();
                TxtAge.Clear();
                TxtGender.Clear();

            }
            else
            {
                MessageBox.Show("Not Save Succesfully");
            }
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            SqlConnection Conn = new SqlConnection(@"Data Source = DESKTOP-8BL3MIG\SQLEXPRESS; Initial Catalog = VPLab; Integrated Security = true;");
            int empid =Convert.ToInt32(TxtId.Text);
            string searchQry = "select * from emp where EmpId ='" + empid + "'";
            Conn.Open();
            SqlCommand cmd = new SqlCommand(searchQry, Conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    TxtId.Text = rdr["EmpId"].ToString();
                    TxtName.Text = rdr["EmpName"].ToString();
                    TxtCNIC.Text = rdr["EmpCNIC"].ToString() ;
                    TxtMs.Text = rdr["EmpMartialStatus"].ToString();
                    TxtAge.Text = rdr["EmpAge"].ToString();
                    TxtGender.Text = rdr["EmpGender"].ToString();
                }
                MessageBox.Show("id is present in a system");
            }else
            {
                MessageBox.Show("This employee id is not found in the System");
            }


        }
        private void COSearch_Click(object sender, EventArgs e)
        {
            SqlConnection Conn = new SqlConnection(@"Data Source = DESKTOP-8BL3MIG\SQLEXPRESS; Initial Catalog = VPLab; Integrated Security = true;");
            int empid = Convert.ToInt32(TxtId.Text);
            string searchQry = "select * from emp where EmpId ='" + empid + "'";
            Conn.Open();
            SqlCommand cmd = new SqlCommand(searchQry, Conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    TxtId.Text = rdr["EmpId"].ToString();
                    TxtName.Text = rdr["EmpName"].ToString();
                    TxtCNIC.Text = rdr["EmpCNIC"].ToString();
                    TxtMs.Text = rdr["EmpMartialStatus"].ToString();
                    TxtAge.Text = rdr["EmpAge"].ToString();
                    TxtGender.Text = rdr["EmpGender"].ToString();
                }
                MessageBox.Show("id is present in a system");
            }
            else
            {
                MessageBox.Show("This employee id is not found in the System");
            }
        }
        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            SqlConnection Conn = new SqlConnection(@"Data Source = DESKTOP-8BL3MIG\SQLEXPRESS; Initial Catalog = VPLab; Integrated Security = true;");
            int empid = Convert.ToInt32(TxtId.Text);
            string deleteQry = "Delete from emp where EmpId ='" + empid + "'";
            Conn.Open();
            SqlCommand cmd = new SqlCommand(deleteQry, Conn);
            int res = cmd.ExecuteNonQuery();
            if (res>0)
            {
                MessageBox.Show("Delete Succesfully");

            }
            else
            {
                MessageBox.Show("Not Delete Succesfully");
            }
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            TxtId.Clear();
            TxtName.Clear();
            TxtCNIC.Clear();
            TxtMs.Clear();
            TxtAge.Clear();
            TxtGender.Clear();
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            int empId = Convert.ToInt32(TxtId.Text);
            string empName = TxtName.Text;
            string empCnic = TxtCNIC.Text;
            string empMs = TxtMs.Text;
            int empAge = Convert.ToInt32(TxtAge.Text);
            string empGedner = TxtGender.Text;
            SqlConnection Conn = new SqlConnection(@"Data Source = DESKTOP-8BL3MIG\SQLEXPRESS; Initial Catalog = VPLab; Integrated Security = true;");
            string updateQry = "update  emp set EmpName = '" + empName + "', EmpCNIC = '" + empCnic + "', EmpMartialStatus = '" + empMs + "', EmpAge = '" + empAge + "', EmpGender = '" + empGedner + "' where EmpId = '"+empId+"'";
            Conn.Open();
            SqlCommand cmd = new SqlCommand(updateQry, Conn);
            var  res = cmd.ExecuteNonQuery();
            if (res > 0)
            {
                MessageBox.Show("Update Succesfully");
                TxtId.Clear();
                TxtName.Clear();
                TxtCNIC.Clear();
                TxtMs.Clear();
                TxtAge.Clear();
                TxtGender.Clear();

            }
            else
            {
                MessageBox.Show("Not Update Succesfully");
            }
        }


    }
}
