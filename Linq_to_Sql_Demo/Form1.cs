using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Linq_to_Sql_Demo
{
    public partial class Form1 : Form
    {
        StudentdbDataContext db;
        List<Student> std_list;
        int index_no = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //    StudentdbDataContext db = new StudentdbDataContext();
            //    dataGridView1.DataSource = db.Students;
            ////    Table<Student> std_tbl = db.Students;
            ////    dataGridView1.DataSource = std_tbl;
            
            db = new StudentdbDataContext();
            std_list = db.Students.ToList();
            DisplayData();
        }

        private void DisplayData()
        {
            IDtextBox1.Text = std_list[index_no].Id.ToString();
            NametextBox2.Text = std_list[index_no].Name_;
            GendertextBox3.Text = std_list[index_no].Gender;
            AgetextBox4.Text = std_list[index_no].Age.ToString();
            ClasstextBox5.Text = std_list[index_no].standard.ToString();
        }
        
       

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(index_no > 0)
            {
                index_no -= 1;
                DisplayData();
            }
            else
            {
                MessageBox.Show("This is First Record");
            }
        }

        private void Nextbutton_Click(object sender, EventArgs e)
        {
            if(index_no < std_list.Count() -1)
            {
                index_no += 1;
                DisplayData();
            }
            else
            {
                MessageBox.Show("This is Last Record");
            }
            
        }
    }


}
