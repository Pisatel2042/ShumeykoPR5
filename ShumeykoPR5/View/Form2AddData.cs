using ShumeykoPR5.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShumeykoPR5.View
{
    public partial class Form2AddData : Form
    {
        public Form2AddData()
        {
            InitializeComponent();
        }

        private void buttonback_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
          //  this.Close();
            form1.Show();
            


        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(NametextBox.Text) || !String.IsNullOrWhiteSpace(GrouptextBox.Text))
            {
                ModelEF ModelEF = new ModelEF();
                Student student = new Student();    
                student.Name = NametextBox.Text;
                student.Group_ = GrouptextBox.Text;

                byte[] bImg = (byte[]) new ImageConverter().ConvertTo(pictureBox1.Image,typeof(byte[]));

                student.Photo = bImg;

                ModelEF.Student.Add(student);
                try
                {
                    ModelEF.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка:{ex}");
                }
                NametextBox.Text = null; 
                GrouptextBox.Text = null;
                pictureBox1.Image = null;   
            }

        }

        private void Form2AddData_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = " Выберите фото сотрудника";
            openFileDialog.Filter = "Файлы JPG, PNG|*.jpg,*.png|Все  файлы (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);    
            }
        }
    }
}
