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

    public partial class Main : Form
    {
        DB db = new DB();
        SqlDataAdapter adapter1 = new SqlDataAdapter();
        DataTable table1 = new DataTable();
        SqlDataAdapter adapter2 = new SqlDataAdapter();
        DataTable table2 = new DataTable();
        SqlDataAdapter adapter3 = new SqlDataAdapter();
        DataTable table3 = new DataTable();
        SqlDataAdapter adapter4 = new SqlDataAdapter();
        DataTable table4 = new DataTable();
        public Main()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonObnovit_Click(object sender, EventArgs e) // редактировать личные данные
        {
            SqlCommand command = new SqlCommand("Update sotrudniki set Familia=@a, Imia=@b, Otchestvo=@c, doljnost=@d, email=@e, data_rojdenia=@f, login=@g, password=@h, proverochnoe_slovo=@i where id_sotrudnika=@j ", db.GetConnection());
            command.Parameters.Add("@a", SqlDbType.NVarChar).Value = Convert.ToString(textBoxSurname.Text);
            command.Parameters.Add("@b", SqlDbType.NVarChar).Value = Convert.ToString(textBoxName.Text);
            command.Parameters.Add("@c", SqlDbType.NVarChar).Value = Convert.ToString(textBoxPatronymic.Text);
            command.Parameters.Add("@d", SqlDbType.NVarChar).Value = Convert.ToString(textBoxDoljnost.Text);
            command.Parameters.Add("@e", SqlDbType.NVarChar).Value = Convert.ToString(textBoxEmail.Text);
            command.Parameters.Add("@f", SqlDbType.Date).Value = Convert.ToDateTime(dateTimePickerBirsday.Text);
            command.Parameters.Add("@g", SqlDbType.NVarChar).Value = Convert.ToString(textBoxLogin.Text);
            command.Parameters.Add("@h", SqlDbType.NVarChar).Value = Convert.ToString(textBoxPassword.Text);
            command.Parameters.Add("@i", SqlDbType.NVarChar).Value = Convert.ToString(textBoxProvS.Text);
            command.Parameters.Add("@j", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            db.closeConnection();
            MessageBox.Show("Данные сохранены!");
        }
       

    public void otobrzayiavka() 
        {
            table3.Clear();
            SqlCommand command3 = new SqlCommand("SELECT zapis_na_kurs.*,Kursi.Nazvanie as Название_курса,sotrudniki.Familia +' '+sotrudniki.Imia+' '+sotrudniki.Otchestvo as ФИО_Сотрудника from zapis_na_kurs,Kursi,sotrudniki where zapis_na_kurs.id_kursa=Kursi.id_kursa and zapis_na_kurs.id_sotrudnika=sotrudniki.id_sotrudnika and zapis_na_kurs.id_sotrudnika=@id_sotrudnika", db.GetConnection());
            command3.Parameters.Add("@id_sotrudnika", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            adapter3.SelectCommand = command3;
            adapter3.Fill(table3);
            db.openConnection();
            this.dataGridViewZapisNaKurs.DataSource = table3;
            this.dataGridViewZapisNaKurs.Columns["id_Zapis_na_Kurs"].Visible = false;
            this.dataGridViewZapisNaKurs.Columns["id_kursa"].Visible = false;
            this.dataGridViewZapisNaKurs.Columns["id_sotrudnika"].Visible = false;
            db.closeConnection();
           

        }
        private void Main_Load(object sender, EventArgs e)
        {       
            otobrzayiavka();
            otobrKurs();
        }

        string a;
        
        private void buttonZapisNaKurs_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Insert into [zapis_na_kurs] (id_kursa,id_sotrudnika) values (@id_kursa,@id_sotrudnika)", db.GetConnection());

            command.Parameters.Add("@id_kursa", SqlDbType.Int).Value = Convert.ToInt32(a);
            command.Parameters.Add("@id_sotrudnika", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            MessageBox.Show("Вы записаны на курс!");
            db.closeConnection();
        }

        private void dataGridViewNapr_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        public void otobrKurs()
        {
            table4.Clear();
            SqlCommand command4 = new SqlCommand("SELECT * from Kursi ", db.GetConnection());
            adapter4.SelectCommand = command4;
            adapter4.Fill(table4);
            db.openConnection();
            this.dataGridViewKurs.DataSource = table4;
            this.dataGridViewKurs.Columns["id_kursa"].Visible = false;      
            db.closeConnection();
            this.dataGridViewKurs.Columns["Napravlenie_kursa"].HeaderText = "Направление курса";
            this.dataGridViewKurs.Columns["Nazvanie"].HeaderText = "Название";
            this.dataGridViewKurs.Columns["Kategoriya_slushatelei"].HeaderText = "Категория слушателей";
            this.dataGridViewKurs.Columns["Celi_programmi"].HeaderText = "Цели программы";
            this.dataGridViewKurs.Columns["Kratkoe_soderjanie"].HeaderText = "Краткое содержание";
            this.dataGridViewKurs.Columns["Prodoljitelnost"].HeaderText = "Продолжительность";
            this.dataGridViewKurs.Columns["Obem_auditornoi_nagruzki"].HeaderText = "Объем аудиторной нагрузки";
            this.dataGridViewKurs.Columns["Stoimost"].HeaderText = "Стоимость";
            this.dataGridViewKurs.Columns["Forma_obucheniya"].HeaderText = "Форма обучения";
            this.dataGridViewKurs.Columns["Data_nachala"].HeaderText = "Дата начала";
            this.dataGridViewKurs.Columns["Data_konca"].HeaderText = "Дата окончания";
            // ширина
            dataGridViewKurs.Columns["Napravlenie_kursa"].DisplayIndex = 1; dataGridViewKurs.Columns[1].HeaderText = "Направление курса"; dataGridViewKurs.Columns[1].Width = 100;
            dataGridViewKurs.Columns["Nazvanie"].DisplayIndex = 2; dataGridViewKurs.Columns[2].HeaderText = "Название"; dataGridViewKurs.Columns[2].Width = 90;
            dataGridViewKurs.Columns["Kategoriya_slushatelei"].DisplayIndex = 3; dataGridViewKurs.Columns[3].HeaderText = "Категория слушателей"; dataGridViewKurs.Columns[3].Width = 110;
            dataGridViewKurs.Columns["Celi_programmi"].DisplayIndex = 4; dataGridViewKurs.Columns[4].HeaderText = "Цели программы"; dataGridViewKurs.Columns[4].Width = 110;
            dataGridViewKurs.Columns["Kratkoe_soderjanie"].DisplayIndex = 5; dataGridViewKurs.Columns[5].HeaderText = "Краткое содержание"; dataGridViewKurs.Columns[5].Width = 130;
            dataGridViewKurs.Columns["Prodoljitelnost"].DisplayIndex = 6; dataGridViewKurs.Columns[6].HeaderText = "Продолжительность"; dataGridViewKurs.Columns[6].Width = 130;
            dataGridViewKurs.Columns["Obem_auditornoi_nagruzki"].DisplayIndex = 7; dataGridViewKurs.Columns[7].HeaderText = "Объем аудиторной нагрузки"; dataGridViewKurs.Columns[7].Width = 130;
            dataGridViewKurs.Columns["Stoimost"].DisplayIndex = 8; dataGridViewKurs.Columns[8].HeaderText = "Стоимость"; dataGridViewKurs.Columns[8].Width = 130;
            dataGridViewKurs.Columns["Forma_obucheniya"].DisplayIndex = 9; dataGridViewKurs.Columns[9].HeaderText = "Форма обучения"; dataGridViewKurs.Columns[9].Width = 130;
            dataGridViewKurs.Columns["Data_nachala"].DisplayIndex = 10; dataGridViewKurs.Columns[10].HeaderText = "Дата начала"; dataGridViewKurs.Columns[10].Width = 130;
            dataGridViewKurs.Columns["Data_konca"].DisplayIndex = 11; dataGridViewKurs.Columns[11].HeaderText = "Дата окончания"; dataGridViewKurs.Columns[11].Width = 130;
        }

        private void buttonVihod_Click(object sender, EventArgs e)
        {
            Authorization frm = new Authorization();
            frm.Show();
            Hide();
        }
    }
}
