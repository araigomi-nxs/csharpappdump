using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin.Controls;
using System.Runtime.InteropServices;
using ComponentFactory.Krypton.Toolkit;

namespace MyStudentGradeApplication
{
    public partial class fmrStudentGradeProgram : KryptonForm
    {
        public fmrStudentGradeProgram()
        {
            InitializeComponent();

            // Disable font scaling so smaller fonts don't shrink the UI
            this.AutoScaleMode = AutoScaleMode.None;

         
            hideProgramBox();
         

        }      

        private void labbtn1_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Tab1");
            materialTabControl1.SelectedTab = tabPage1;
            hideProgramBox();
        }
        private void labbtn2_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Tab2");
            materialTabControl1.SelectedTab = tabPage2;
            materialComboBox2.SelectedItem = "";
            materialComboBox2.Items.Clear();
            LoadComeBoxData();
            hideProgramBox();
        }
        private void labbtn3_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Tab3");
            materialTabControl1.SelectedTab = tabPage2;
         
            programlbl.Visible = true;
            programcb.Visible = true;
            materialComboBox2.SelectedItem = "";
            materialComboBox2.Items.Clear();
            LoadComboBoxData2();



        }

        private void computeAverageBtn_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Button clicked");
            if (nametb.Text != "" && subtb1.Text != "" && subtb2.Text != "" && subtb3.Text != "" && subtb4.Text != "" && subtb5.Text != "")
            {
                String name = nametb.Text;
                Double average = 0;
                average += Convert.ToDouble(subtb1.Text.ToString().Trim());
                average += Convert.ToDouble(subtb2.Text.ToString().Trim());
                average += Convert.ToDouble(subtb3.Text.ToString().Trim());
                average += Convert.ToDouble(subtb4.Text.ToString().Trim());
                average += Convert.ToDouble(subtb5.Text.ToString().Trim());
                resultlb.Text ="The student "+ (average>=75.00? "passed" :"failed") +". The general average of "+
                    name+" is " +Convert.ToString(average / 5);
            }
            else
            {
               resultlb.Text = "Please fill in all the fields.";
            }
        }
        private void registerBtn_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Register button clicked");
            if (materialTextBox21.Text != "" && materialTextBox22.Text != "" && materialTextBox23.Text != "")
            {
                if (materialComboBox1.SelectedItem != null && materialComboBox2.SelectedItem != null && materialComboBox3.SelectedItem != null)
                {
                    String name = $"{materialTextBox23.Text} {materialTextBox22.Text}  {materialTextBox21.Text} ";
                    String DOB = $"{materialComboBox1.SelectedItem.ToString()}/{materialComboBox2.SelectedItem.ToString()}/{materialComboBox3.SelectedItem.ToString()}";
                    String gender = materialRadioButton1.Checked ? "Male" : "Female";
                   

                    if (programlbl.Visible)
                    {
                        String progam = programcb.Text != null ? programcb.Text.ToString() : "N/A";
                        MessageBox.Show($"Name: {name}\nGender: {gender}\nDate of Birth: {DOB}\nProgram Course: {progam}");
                    }
                    else
                    {
                        MessageBox.Show($"Name: {name}\nGender: {gender}\nDate of Birth: {DOB}");
                    }

                }
                else
                {
                    MessageBox.Show("Please select a valid date of birth.");
                }
            }
            else

            {
                MessageBox.Show("Please fill in all the fields.");

            }


        }






        private void materialLabel9_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel10_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel12_Click(object sender, EventArgs e)
        {

        }

        private void materialTextBox23_Click(object sender, EventArgs e)
        {

        }

        private void materialRadioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        public void LoadComeBoxData()
        {
            for( int i = 1; i <= 31; i++)
            {
                materialComboBox1.Items.Add(i);
            }
            for (int i = 1; i <= 12; i++)
            {
                materialComboBox2.Items.Add(i);
            }
            for (int i = 1900; i <= 2026; i++)
            {
                materialComboBox3.Items.Add(i);
            }

        }
      
        public void LoadComboBoxData2()
        {
            
            String[] months = new String[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            for (int i = 1; i <= 31; i++)
            {
                materialComboBox1.Items.Add(i);
            }
            
            for (int i = 1900; i <= 2026; i++)
            {
                materialComboBox3.Items.Add(i);
            }

            
            foreach (String month in months)
            {
                materialComboBox2.Items.Add(month);
            }

            List<String> programs = new List<String>() { "Bachelor of Science in Information Technology", "Bachelor of Science in Computer Science", "Bachelor of Science in Information Systems", "Bachelor of Science in Computer Engineering" };
            //programcb.DataSource= programs;

            foreach (String program in programs)
            {
                programcb.Items.Add(program);
                        
            }


        }
        public void hideProgramBox() {
            programlbl.Visible = false;
            programcb.Visible = false;
        }

        private void fmrStudentGradeProgram_Load(object sender, EventArgs e)
        {

        }

        private void nametb_Click(object sender, EventArgs e)
        {

        }

        private void subtb1_Click(object sender, EventArgs e)
        {

        }

        private void kryptonPalette1_PalettePaint(object sender, PaletteLayoutEventArgs e)
        {

        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void materialLabel2_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonLabel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel13_Click(object sender, EventArgs e)
        {

        }

        private void materialTextBox22_TextChanged(object sender, EventArgs e)
        {

        }

        private void browseBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

          
            openFileDialog.Title = "Select an Image";
            openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files (*.*)|*.*";
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
           
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            }
        }
    }



    public static class MainProgram
    {
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new fmrStudentGradeProgram());
        }
    }
}
