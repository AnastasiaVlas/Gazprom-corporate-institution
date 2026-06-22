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
    public partial class Stajernaya : Form
    {
        DB db = new DB();
        SqlDataAdapter adapter1 = new SqlDataAdapter();
        DataTable table1 = new DataTable();
        SqlDataAdapter adapter2 = new SqlDataAdapter();
        DataTable table2 = new DataTable();
        SqlDataAdapter adapter3 = new SqlDataAdapter();
        DataTable table3 = new DataTable();
        string a; byte[] docum;

        public Stajernaya()
        {
            InitializeComponent();
        }

        private void labelSurname_Click(object sender, EventArgs e)
        {

        }

        private void Stajernaya_FormClosing(object sender, FormClosingEventArgs e)
        {
            Authorization frm = new Authorization();
            frm.Show();
            Hide();
        }

        private void buttonObnovit_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog(); // создаем диалоговое окно
            openFileDialog.ShowDialog(); // показываем
            byte[] image_bytes = File.ReadAllBytes(openFileDialog.FileName); // получаем байты выбранного файла
            SqlCommand command = new SqlCommand("Update [stajeri] set  Familia=@Familia,Imia=@Imia,Otchestvo=@Otchestvo,nomer_telefona=@nomer_telefona,seria_pasporta=@seria_pasporta,nomer_pasporta=@nomer_pasporta,login=@login,password=@password,foto_lichnoe=@foto_lichnoe, data_rojdenia=@data_rojdenia,o_sebe=@o_sebe, email=@email where id_stajera=@id_stajera", db.GetConnection());
            command.Parameters.Add("@id_stajera", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            command.Parameters.Add("@Familia", SqlDbType.NVarChar).Value = Convert.ToString(textBoxSurname.Text);
            command.Parameters.Add("@Imia", SqlDbType.NVarChar).Value = Convert.ToString(textBoxName.Text);
            command.Parameters.Add("@Otchestvo", SqlDbType.NVarChar).Value = Convert.ToString(textBoxPatronymic.Text);
            command.Parameters.Add("@nomer_telefona", SqlDbType.NVarChar).Value = Convert.ToString(textBoxTelephone.Text);
            command.Parameters.Add("@seria_pasporta", SqlDbType.Int).Value = Convert.ToInt32(textBoxSeria.Text);
            command.Parameters.Add("@nomer_pasporta", SqlDbType.Int).Value = Convert.ToInt32(textBoxNumber.Text);
            command.Parameters.Add("@login", SqlDbType.NVarChar).Value = Convert.ToString(textBoxLogin.Text);
            command.Parameters.Add("@password", SqlDbType.NVarChar).Value = Convert.ToString(textBoxPassword.Text);
            command.Parameters.Add("@foto_lichnoe", SqlDbType.Image, 1000000).Value = image_bytes;          
            command.Parameters.Add("@data_rojdenia", SqlDbType.Date).Value = Convert.ToDateTime(dateTimePickerBirsday.Text);     
            command.Parameters.Add("@o_sebe", SqlDbType.NVarChar).Value = Convert.ToString(textBoxPrimichanie.Text);
            command.Parameters.Add("@email", SqlDbType.NVarChar).Value = Convert.ToString(textBoxEmail.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            MessageBox.Show("Данные сохранены!");
            db.closeConnection();
        }
        private void otobrStajirovki()
        {
            table1.Clear();
            SqlCommand command = new SqlCommand("select * from Napravlenie_stajirovki", db.GetConnection());
            adapter1.SelectCommand = command;
            adapter1.Fill(table1);
            db.openConnection();

            comboBox1.DataSource = table1.DefaultView;
            comboBox1.DisplayMember = "Nazvanie";
            comboBox1.ValueMember = "id_NaprStajirovki";

            
           
            
                db.closeConnection();

        }
        public void otobrzayiavki()
        {
            table3.Clear();
            SqlCommand command3 = new SqlCommand("SELECT zapis.data_s,zapis.data_po, Napravlenie_stajirovki.Nazvanie,sotrudniki.Familia,zapis.Comment FROM zapis,Napravlenie_stajirovki,sotrudniki where id_stajera=@id_stajera and zapis.id_NaprStajirovki=Napravlenie_stajirovki.id_NaprStajirovki and zapis.id_sotrudnika=sotrudniki.id_sotrudnika ", db.GetConnection());
            command3.Parameters.Add("@id_stajera", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            adapter3.SelectCommand = command3;
            adapter3.Fill(table3);
            db.openConnection();
            this.dataGridViewMoiStajirovki.DataSource = table3;

            db.closeConnection();
            this.dataGridViewMoiStajirovki.Columns["data_s"].HeaderText = "Дата_начала";
            this.dataGridViewMoiStajirovki.Columns["data_po"].HeaderText = "Дата_окончания";
            this.dataGridViewMoiStajirovki.Columns["Nazvanie"].HeaderText = "Направление_стажировки";
            this.dataGridViewMoiStajirovki.Columns["Familia"].HeaderText = "Сотрудники";
            this.dataGridViewMoiStajirovki.Columns["Comment"].HeaderText = "Комментарий";

            
        }
        private void buttonZapisS_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Insert into [zapis] (id_NaprStajirovki,id_stajera) values (@id_NaprStajirovki,@id_stajera)", db.GetConnection());

            command.Parameters.Add("@id_NaprStajirovki", SqlDbType.Int).Value = Convert.ToInt32(a);
            command.Parameters.Add("@id_stajera", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            

            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            MessageBox.Show("Данные сохранены! Ваша заявка будет рассмотрена в течение 1 рабочего дня.");
            db.closeConnection();
        }
        private void otobrStajiTreb()
        {
            textBox1.Text=" ";
                table2.Clear();
                SqlCommand command2 = new SqlCommand("select Trebovaniya from Napravlenie_stajirovki where id_NaprStajirovki=@id_NaprStajirovki", db.GetConnection());
                command2.Parameters.Add("@id_NaprStajirovki", SqlDbType.Int).Value = Convert.ToInt32(table1.Rows[comboBox1.SelectedIndex][0]);
                adapter2.SelectCommand = command2;
                adapter2.Fill(table2);
                db.openConnection();
                textBox1.Text=table2.Rows[0][0].ToString();

                db.closeConnection();
            
        }
            private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
            {
            a = comboBox1.SelectedValue.ToString();
            otobrStajiTreb();
            


            }

        private void Stajernaya_Load(object sender, EventArgs e)
        {
            otobrStajirovki();
            otobrzayiavki();
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {

            otobrStajiTreb();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        
        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog(); // создаем диалоговое окно
            openFileDialog.ShowDialog(); // показываем
            var stream = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read);
                var reader = new BinaryReader(stream);
                docum = reader.ReadBytes((int)stream.Length);
            SqlCommand command = new SqlCommand("Update  [stajeri] set foto_pasporta=@foto_pasporta where id_stajera=@id_stajera", db.GetConnection());
            command.Parameters.Add("@foto_pasporta", SqlDbType.VarBinary).Value = docum;
            command.Parameters.Add("@id_stajera", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            MessageBox.Show("Данные сохранены!");
            db.closeConnection();

        }

        private void buttonDobDip_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog(); // создаем диалоговое окно
            openFileDialog.ShowDialog(); // показываем
            var stream = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read);
            var reader = new BinaryReader(stream);
            docum = reader.ReadBytes((int)stream.Length);
            SqlCommand command = new SqlCommand("Update  [stajeri] set skan_diploma=@skan_diploma where id_stajera=@id_stajera", db.GetConnection());
            command.Parameters.Add("@skan_diploma", SqlDbType.VarBinary).Value = docum;
            command.Parameters.Add("@id_stajera", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            MessageBox.Show("Данные сохранены!");
            db.closeConnection();
        }

        private void buttonVihod_Click(object sender, EventArgs e)
        {
            Authorization frm = new Authorization();
            frm.Show();
            Hide();
        }
    }
}
