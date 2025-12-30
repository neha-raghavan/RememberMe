using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace RememberMe
{
    public partial class Form1 : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public Form1()
        {
            InitializeComponent();
            LoadCredential();
        }
        void SaveCredentials()
        {
            if (checkBox2.Checked == true)
            {
             //  RememberMe.Properties.Settings.Default.Savepassword=textBox1.Text;
                Properties.Settings.Default.Username=textBox1.Text;
                Properties.Settings.Default.Password=textBox2.Text;
                Properties.Settings.Default.Save();

            }
            else
            {
                Properties.Settings.Default.Username ="";
                Properties.Settings.Default.Password ="";
                Properties.Settings.Default.Save();
            }
        }

        void LoadCredential()
        {
            if (Properties.Settings.Default.Username != string.Empty)
            {
                textBox1.Text=Properties.Settings.Default.Username;
                textBox2.Text=Properties.Settings.Default.Password;
                checkBox2.Checked = true;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool check=checkBox1.Checked;
            switch(check)
            {
                case true:
                    textBox2.UseSystemPasswordChar=false; break;
                default:
                    textBox2.UseSystemPasswordChar=true; break;
            }
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {

            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from signup where Email=@email and pass=@pass";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@email", textBox1.Text);
            cmd.Parameters.AddWithValue("@pass", textBox2.Text);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.HasRows == true)
            {
                MessageBox.Show("Login Successfully !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SaveCredentials();
                Form2 db = new Form2();
                this.Hide();
                db.Show();
            }
            else
            {
                MessageBox.Show("Login Failed !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            con.Close();

        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                textBox1.Focus();
                errorProvider1.SetError(this.textBox1, "Please Fill This field");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text))
            {
                textBox2.Focus();
                errorProvider1.SetError(this.textBox2, "Please Fill This field");
            }
            else
            {
                errorProvider2.Clear();
            }
        }
    }
}
