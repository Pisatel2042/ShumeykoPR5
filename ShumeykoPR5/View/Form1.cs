using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShumeykoPR5.Model;
using ShumeykoPR5.View;

namespace ShumeykoPR5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ModelEF model = new ModelEF();
            dataGridView1.DataSource = model.Student.ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Form2AddData from2 = new Form2AddData();
          //  this.Close();
            from2.Show();

        }
    }
}
