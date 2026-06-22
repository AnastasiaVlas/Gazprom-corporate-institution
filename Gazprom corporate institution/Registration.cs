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
    public partial class Registration : Form
    {

        DB db = new DB();
        SqlDataAdapter adapter1 = new SqlDataAdapter();
        DataTable tabel1 = new DataTable();
        public Registration()
        {
            InitializeComponent();
        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonRegistation_Click(object sender, EventArgs e) 
        {
            if (textBoxSurnameR.Text == "" || textBoxNameR.Text == "" || textBoxPatronymicR.Text == "" || textBoxTelephoneR.Text == "" || textBoxEmailR.Text == "" || dateTimePickerBirsdayR.Text == "" || textBoxLoginR.Text == "" || textBoxPasswordR.Text == "")
            {
                MessageBox.Show("Вы ввели не все поля");
            }
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog(); // создаем диалоговое окно
                openFileDialog.ShowDialog(); // показываем
                byte[] image_bytes = File.ReadAllBytes(openFileDialog.FileName); // получаем байты выбранного файла
                SqlCommand command = new SqlCommand("Insert into [stajeri] (Familia,Imia,Otchestvo,nomer_telefona,email,data_rojdenia,login,password,foto_lichnoe) values (@Familia,@Imia,@Otchestvo,@nomer_telefona,@email,@data_rojdenia,@login,@password,@foto_lichnoe)", db.GetConnection());

                command.Parameters.Add("@Familia", SqlDbType.NVarChar).Value = Convert.ToString(textBoxSurnameR.Text);
                command.Parameters.Add("@Imia", SqlDbType.NVarChar).Value = Convert.ToString(textBoxNameR.Text);
                command.Parameters.Add("@Otchestvo", SqlDbType.NVarChar).Value = Convert.ToString(textBoxPatronymicR.Text);
                command.Parameters.Add("@nomer_telefona", SqlDbType.NVarChar).Value = Convert.ToString(textBoxTelephoneR.Text);
                command.Parameters.Add("@email", SqlDbType.NVarChar).Value = Convert.ToString(textBoxEmailR.Text);
                command.Parameters.Add("@data_rojdenia", SqlDbType.Date).Value = Convert.ToDateTime(dateTimePickerBirsdayR.Text);
                command.Parameters.Add("@login", SqlDbType.NVarChar).Value = Convert.ToString(textBoxLoginR.Text);
                command.Parameters.Add("@password", SqlDbType.NVarChar).Value = Convert.ToString(textBoxPasswordR.Text);
                command.Parameters.Add("@foto_lichnoe", SqlDbType.Image, 1000000).Value = image_bytes;
                              
                db.openConnection();
                SqlDataReader sqlDataReader = command.ExecuteReader();
                MessageBox.Show("Данные сохранены!");
                db.closeConnection();
        }
            catch
            {
                MessageBox.Show("Произошла ошибка, попробуйте ещё раз");
            }
}

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonVihod_Click(object sender, EventArgs e)
        {
            Authorization frm = new Authorization();
            frm.Show();
            Hide();
        }
    }
}
