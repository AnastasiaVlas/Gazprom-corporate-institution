using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace Gazprom_corporate_institution
{
    public partial class Authorization : Form
    {
        DB db = new DB();

        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable tabel = new DataTable();
        public Authorization()
        {
            InitializeComponent();
        }

        private void Password_Click(object sender, EventArgs e)
        {

        }

        private void Login_Click(object sender, EventArgs e)
        {

        }

        private void ButtonVoiti_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Сотрудник")
            {


                SqlCommand command = new SqlCommand("Select * from sotrudniki Where login=@login and password=@password and proverochnoe_slovo=@proverochnoe_slovo", db.GetConnection());
                command.Parameters.Add("@login", SqlDbType.NVarChar).Value = Convert.ToString(textLogin.Text);
                command.Parameters.Add("@password", SqlDbType.NVarChar).Value = Convert.ToString(textpassword.Text);
                command.Parameters.Add("@proverochnoe_slovo", SqlDbType.NVarChar).Value = Convert.ToString(textKod.Text);
                adapter.SelectCommand = command;
                adapter.Fill(tabel);
                if (tabel.Rows.Count > 0)
                {
                    if (tabel.Rows[0]["doljnost"].ToString() == "Сотрудник")
                    {
                        Main frm = new Main();
                        frm.textBoxCode.Text = tabel.Rows[0][0].ToString();
                        frm.textBoxSurname.Text = tabel.Rows[0][1].ToString();
                        frm.textBoxName.Text = tabel.Rows[0][2].ToString();
                        frm.textBoxPatronymic.Text = tabel.Rows[0][3].ToString();
                        frm.textBoxDoljnost.Text = tabel.Rows[0][4].ToString();
                        frm.textBoxEmail.Text = tabel.Rows[0][5].ToString();
                        frm.dateTimePickerBirsday.Value = Convert.ToDateTime(tabel.Rows[0][6]);
                        frm.textBoxLogin.Text = tabel.Rows[0][7].ToString();
                        frm.textBoxPassword.Text = tabel.Rows[0][8].ToString();                       
                        frm.textBoxProvS.Text = tabel.Rows[0][9].ToString();         
                        frm.Show();
                        Hide();
                    }
                    if (tabel.Rows[0]["doljnost"].ToString() == "Сотрудник отдела кадров")
                    {
                        OcnoSotr frm = new OcnoSotr();
                        frm.Show();
                        Hide();
                    }
                    
                }
            }
         else   if (comboBox1.Text == "Стажёр")
            {
                SqlCommand command = new SqlCommand("Select * from stajeri Where login=@login and password=@password", db.GetConnection());
                command.Parameters.Add("@login", SqlDbType.NVarChar).Value = Convert.ToString(textLogin.Text);
                command.Parameters.Add("@password", SqlDbType.NVarChar).Value = Convert.ToString(textpassword.Text);
                adapter.SelectCommand = command;
                adapter.Fill(tabel);
                if (tabel.Rows.Count > 0)
                {
                    Stajernaya frm = new Stajernaya();
                    frm.textBoxCode.Text = tabel.Rows[0][0].ToString();
                    frm.textBoxSurname.Text = tabel.Rows[0][1].ToString();
                    frm.textBoxName.Text = tabel.Rows[0][2].ToString();
                    frm.textBoxPatronymic.Text = tabel.Rows[0][3].ToString();
                    frm.textBoxTelephone.Text = tabel.Rows[0][4].ToString();
                    frm.textBoxSeria.Text = tabel.Rows[0][5].ToString();
                    frm.textBoxNumber.Text = tabel.Rows[0][6].ToString();
                    frm.textBoxLogin.Text = tabel.Rows[0][7].ToString();
                    frm.textBoxPassword.Text = tabel.Rows[0][8].ToString();
                    frm.dateTimePickerBirsday.Value = Convert.ToDateTime(tabel.Rows[0][11]);
                    frm.textBoxPrimichanie.Text = tabel.Rows[0][13].ToString();
                    frm.textBoxEmail.Text = tabel.Rows[0][14].ToString();

                    MemoryStream ms = new MemoryStream((byte[])tabel.Rows[0][9]);
                    frm.pictureBoxPhoto.Image = new Bitmap(ms);

                    frm.Show();
                    Hide();
                }
                else
                {
                    MessageBox.Show("Указаны неверные данные");
                }

            }
        }

        private void labelSlovo_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSlovo_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 1)
            {
                textKod.Visible = true;
                labelSlovo.Visible = true;
                buttonReg.Visible = false;
            }
            else
            {
                textKod.Visible = false;
                labelSlovo.Visible = false;
                buttonReg.Visible = true;
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonReg_Click(object sender, EventArgs e)
        {
            Registration frm = new Registration();
            frm.Show();
            Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
