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
using System.Diagnostics;
using ExcelObj = Microsoft.Office.Interop.Excel;


namespace Gazprom_corporate_institution
{
    public partial class OcnoSotr : Form
    {
        DB db = new DB();
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable tabel = new DataTable();
        SqlDataAdapter adapter2 = new SqlDataAdapter();
        DataTable tabel2 = new DataTable();
        SqlDataAdapter adapter3 = new SqlDataAdapter();
        DataTable tabel3 = new DataTable();
        SqlDataAdapter adapter4 = new SqlDataAdapter();
        DataTable tabel4 = new DataTable();
        SqlDataAdapter adapter5 = new SqlDataAdapter();
        DataTable table5 = new DataTable();
        SqlDataAdapter adapter6 = new SqlDataAdapter();
        DataTable table6 = new DataTable();
        SqlDataAdapter adapter7 = new SqlDataAdapter();
        DataTable table7 = new DataTable();
        SqlDataAdapter adapter8 = new SqlDataAdapter();
        DataTable table8 = new DataTable();
        SqlDataAdapter adapter9 = new SqlDataAdapter();
        DataTable table9 = new DataTable();
        SqlDataAdapter adapter10 = new SqlDataAdapter();
        DataTable table10 = new DataTable();
        public OcnoSotr()
        {
            InitializeComponent();
        }

        public void otobrStajeri()
        {
            tabel.Clear();
            SqlCommand command = new SqlCommand("Select * from stajeri", db.GetConnection());
            adapter.SelectCommand = command;
            adapter.Fill(tabel);
            db.openConnection();
            this.dataGridViewStajeri.DataSource = tabel;
            this.dataGridViewStajeri.Columns["id_stajera"].Visible = false;
            db.closeConnection();
            this.dataGridViewStajeri.Columns["Familia"].HeaderText = "Фамилия";
            this.dataGridViewStajeri.Columns["Imia"].HeaderText = "Имя";
            this.dataGridViewStajeri.Columns["Otchestvo"].HeaderText = "Отчество";
            this.dataGridViewStajeri.Columns["nomer_telefona"].HeaderText = "Телефон";
            this.dataGridViewStajeri.Columns["seria_pasporta"].HeaderText = "Серия паспорта";
            this.dataGridViewStajeri.Columns["nomer_pasporta"].HeaderText = "Номер паспорта";
            this.dataGridViewStajeri.Columns["login"].HeaderText = "Логин";
            this.dataGridViewStajeri.Columns["password"].HeaderText = "Пароль";
            this.dataGridViewStajeri.Columns["data_rojdenia"].HeaderText = "Дата рождения";
            this.dataGridViewStajeri.Columns["o_sebe"].HeaderText = "О себе";
            this.dataGridViewStajeri.Columns["email"].HeaderText = "Почта";
            // ширина
            dataGridViewStajeri.Columns["Familia"].DisplayIndex = 1; dataGridViewStajeri.Columns[1].HeaderText = "Фамилия"; dataGridViewStajeri.Columns[1].Width = 100;
            dataGridViewStajeri.Columns["Imia"].DisplayIndex = 2; dataGridViewStajeri.Columns[2].HeaderText = "Имя"; dataGridViewStajeri.Columns[2].Width = 90;
            dataGridViewStajeri.Columns["Otchestvo"].DisplayIndex = 3; dataGridViewStajeri.Columns[3].HeaderText = "Отчество"; dataGridViewStajeri.Columns[3].Width = 130;
            dataGridViewStajeri.Columns["nomer_telefona"].DisplayIndex = 4; dataGridViewStajeri.Columns[4].HeaderText = "Телефон"; dataGridViewStajeri.Columns[4].Width = 120;
            dataGridViewStajeri.Columns["seria_pasporta"].DisplayIndex = 5; dataGridViewStajeri.Columns[5].HeaderText = "Серия паспорта"; dataGridViewStajeri.Columns[5].Width = 90;
            dataGridViewStajeri.Columns["nomer_pasporta"].DisplayIndex = 6; dataGridViewStajeri.Columns[6].HeaderText = "Номер паспорта"; dataGridViewStajeri.Columns[6].Width = 90;
            dataGridViewStajeri.Columns["login"].DisplayIndex = 7; dataGridViewStajeri.Columns[7].HeaderText = "Логин"; dataGridViewStajeri.Columns[7].Width = 150;
            dataGridViewStajeri.Columns["password"].DisplayIndex = 8; dataGridViewStajeri.Columns[8].HeaderText = "Пароль"; dataGridViewStajeri.Columns[8].Width = 130;
            dataGridViewStajeri.Columns["data_rojdenia"].DisplayIndex = 11; dataGridViewStajeri.Columns[11].HeaderText = "Дата рождения"; dataGridViewStajeri.Columns[11].Width = 130;
            dataGridViewStajeri.Columns["o_sebe"].DisplayIndex = 13; dataGridViewStajeri.Columns[13].HeaderText = "О себе"; dataGridViewStajeri.Columns[13].Width = 600;
            dataGridViewStajeri.Columns["email"].DisplayIndex = 14; dataGridViewStajeri.Columns[14].HeaderText = "Почта"; dataGridViewStajeri.Columns[14].Width = 150;
            //dataGridViewStajeri.AutoSizeColumns();
            //dataGridViewStajeri.AutoSizeColumnsMode();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            otobrStajeri();
            otobrZapis();
            otobrNapr();
            otobrKurs();
            otobrStajirovki();
            otobrSotr1();
            otobrStajeri1();
            otobrzayiavka();
            otobrSotr2();
            otobrNazv1();
            //dataGridViewKurs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewKurs.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewKurs.RowTemplate.Height = 200;
            dataGridViewZapisNaKurs.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewZapisNaKurs.RowTemplate.Height = 50;

            dataGridViewStajirovki.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewStajirovki.RowTemplate.Height = 190;
        }

        private void dataGridViewStajeri_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            textBoxCode.Text = dataGridViewStajeri.CurrentRow.Cells[0].Value.ToString();
            textBoxSurname.Text = dataGridViewStajeri.CurrentRow.Cells[1].Value.ToString();
            textBoxName.Text = dataGridViewStajeri.CurrentRow.Cells[2].Value.ToString();
            textBoxOtchestvo.Text = dataGridViewStajeri.CurrentRow.Cells[3].Value.ToString();
            textBoxTelephone.Text = dataGridViewStajeri.CurrentRow.Cells[4].Value.ToString();
            textBoxSeria.Text = dataGridViewStajeri.CurrentRow.Cells[5].Value.ToString();
            textBoxNomer.Text = dataGridViewStajeri.CurrentRow.Cells[6].Value.ToString();
            textBoxLogin.Text = dataGridViewStajeri.CurrentRow.Cells[7].Value.ToString();
            textBoxPassword.Text = dataGridViewStajeri.CurrentRow.Cells[8].Value.ToString();
            dateTimePickerBirsdayR.Text = dataGridViewStajeri.CurrentRow.Cells[11].Value.ToString();
            textBoxo.Text = dataGridViewStajeri.CurrentRow.Cells[13].Value.ToString();
            textBoxPochta.Text = dataGridViewStajeri.CurrentRow.Cells[14].Value.ToString();
            
        }

        public void otobrZapis()
        {
            tabel2.Clear();
            SqlCommand command = new SqlCommand("Select zapis.id_zapisi, zapis.data_s, zapis.data_po, zapis.id_NaprStajirovki, zapis.id_sotrudnika, zapis.id_stajera, zapis.Comment, sotrudniki.Familia +' '+sotrudniki.Imia+' '+sotrudniki.Otchestvo as Сотрудники , Napravlenie_stajirovki.Nazvanie as Направление_стажировки , stajeri.Familia +' '+stajeri.Imia+' '+stajeri.Otchestvo as Стажеры from zapis, stajeri, Napravlenie_stajirovki, sotrudniki where zapis.id_sotrudnika=sotrudniki.id_sotrudnika and zapis.id_NaprStajirovki=Napravlenie_stajirovki.id_NaprStajirovki and zapis.id_stajera=stajeri.id_stajera ", db.GetConnection());
            adapter2.SelectCommand = command;
            adapter2.Fill(tabel2);
            db.openConnection();
            this.dataGridViewzapis.DataSource = tabel2;
            this.dataGridViewzapis.Columns["id_zapisi"].Visible = false;
            this.dataGridViewzapis.Columns["id_NaprStajirovki"].Visible = false;
            this.dataGridViewzapis.Columns["id_sotrudnika"].Visible = false;
            this.dataGridViewzapis.Columns["id_stajera"].Visible = false;
            db.closeConnection();
            this.dataGridViewzapis.Columns["data_s"].HeaderText = "Дата начала";
            this.dataGridViewzapis.Columns["data_po"].HeaderText = "Дата окончания";
            this.dataGridViewzapis.Columns["Направление_стажировки"].HeaderText = "Направление стажировки";
            this.dataGridViewzapis.Columns["Сотрудники"].HeaderText = "Сотрудники";
            this.dataGridViewzapis.Columns["Стажеры"].HeaderText = "Стажеры";
            this.dataGridViewzapis.Columns["Comment"].HeaderText = "Комментарий";
            // ширина
            dataGridViewzapis.Columns["data_s"].DisplayIndex = 1; dataGridViewzapis.Columns[1].HeaderText = "Дата начала"; dataGridViewzapis.Columns[1].Width = 90;
            dataGridViewzapis.Columns["data_po"].DisplayIndex = 2; dataGridViewzapis.Columns[2].HeaderText = "Дата окончания"; dataGridViewzapis.Columns[2].Width = 90;
            //dataGridViewzapis.Columns["Направление_стажировки"].DisplayIndex = 3; dataGridViewzapis.Columns[3].HeaderText = "Направление стажировки"; dataGridViewzapis.Columns[3].Width = 290;
            //dataGridViewzapis.Columns["Сотрудники"].DisplayIndex = 4; dataGridViewzapis.Columns[4].HeaderText = "Сотрудники"; dataGridViewzapis.Columns[4].Width = 190;
            //dataGridViewzapis.Columns["Стажеры"].DisplayIndex = 5; dataGridViewzapis.Columns[5].HeaderText = "Стажеры"; dataGridViewzapis.Columns[5].Width = 190;
            dataGridViewzapis.Columns["Comment"].DisplayIndex = 6; dataGridViewzapis.Columns[6].HeaderText = "Комментарий"; dataGridViewzapis.Columns[6].Width = 130;
            
            this.dataGridViewzapis.Columns["Направление_стажировки"].Width = 400;
            this.dataGridViewzapis.Columns["Сотрудники"].Width = 235;
            this.dataGridViewzapis.Columns["Стажеры"].Width = 275;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void SelectItemByDisplayMember(ComboBox cb, string value, bool contains = false)
        {
           
            for (int i = 0; i < cb.Items.Count; i++)
            {
                var prop = cb.Items[i].GetType().GetProperty(cb.ValueMember);

                if (prop != null)
                {
                    bool find;
                    if (contains)
                    {
                        find = prop.GetValue(cb.SelectedValue, null).ToString().Contains(value);
                    }
                    else
                    {
                        find = prop.GetValue(cb.SelectedValue, null).ToString() == value;
                    }
                    if (find)
                    {
                        cb.SelectedValue = i; 
                     
                        break;
                    }
                }
            }
        }
        private void dataGridViewzapis_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
                textBoxzapis.Text = dataGridViewzapis.CurrentRow.Cells[0].Value.ToString();
                textBoxS.Text = dataGridViewzapis.CurrentRow.Cells[1].Value.ToString();
                textBoxPo.Text = dataGridViewzapis.CurrentRow.Cells[2].Value.ToString();
                comboBox1.SelectedValue = dataGridViewzapis.CurrentRow.Cells[3].Value.ToString();
            try { 
                comboBox2.SelectedValue = dataGridViewzapis.CurrentRow.Cells[4].Value.ToString();
               }
            catch
            {
                comboBox2.SelectedValue = 3;
            }
         

           

            comboBox3.SelectedValue = dataGridViewzapis.CurrentRow.Cells[5].Value.ToString();
                textBoxComment.Text = dataGridViewzapis.CurrentRow.Cells[6].Value.ToString();

        }
        public void otobrNapr()
        {
            tabel3.Clear();
            SqlCommand command = new SqlCommand("Select * from Napravlenie_stajirovki", db.GetConnection());
            adapter3.SelectCommand = command;
            adapter3.Fill(tabel3);
            db.openConnection();
            this.dataGridViewStajirovki.DataSource = tabel3;
            this.dataGridViewStajirovki.Columns["id_NaprStajirovki"].Visible = false;
            db.closeConnection();
            this.dataGridViewStajirovki.Columns["Nazvanie"].HeaderText = "Направление";
            this.dataGridViewStajirovki.Columns["Trebovaniya"].HeaderText = "Требования";
            // ширина
            dataGridViewStajirovki.Columns["Nazvanie"].DisplayIndex = 1; dataGridViewStajirovki.Columns[1].HeaderText = "Направление"; dataGridViewStajirovki.Columns[1].Width = 300;
            dataGridViewStajirovki.Columns["Trebovaniya"].DisplayIndex = 2; dataGridViewStajirovki.Columns[2].HeaderText = "Требования"; dataGridViewStajirovki.Columns[2].Width = 600;
            
        }

        private void dataGridViewStajirovki_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            textBoxCodeNapr.Text = dataGridViewStajirovki.CurrentRow.Cells[0].Value.ToString();
            textBoxNaz.Text = dataGridViewStajirovki.CurrentRow.Cells[1].Value.ToString();
            textBoxTreb.Text = dataGridViewStajirovki.CurrentRow.Cells[2].Value.ToString();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        public void otobrKurs()
        {
            tabel4.Clear();
            SqlCommand command = new SqlCommand("Select * from Kursi", db.GetConnection());
            adapter4.SelectCommand = command;
            adapter4.Fill(tabel4);
            db.openConnection();
            this.dataGridViewKurs.DataSource = tabel4;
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
            dataGridViewKurs.Columns["Napravlenie_kursa"].DisplayIndex = 1; dataGridViewKurs.Columns[1].HeaderText = "Направление курса"; dataGridViewKurs.Columns[1].Width = 150;
            dataGridViewKurs.Columns["Nazvanie"].DisplayIndex = 2; dataGridViewKurs.Columns[2].HeaderText = "Название"; dataGridViewKurs.Columns[2].Width = 150;
            dataGridViewKurs.Columns["Kategoriya_slushatelei"].DisplayIndex = 3; dataGridViewKurs.Columns[3].HeaderText = "Категория слушателей"; dataGridViewKurs.Columns[3].Width = 150;
            dataGridViewKurs.Columns["Celi_programmi"].DisplayIndex = 4; dataGridViewKurs.Columns[4].HeaderText = "Цели программы"; dataGridViewKurs.Columns[4].Width = 200;
            dataGridViewKurs.Columns["Kratkoe_soderjanie"].DisplayIndex = 5; dataGridViewKurs.Columns[5].HeaderText = "Краткое содержание"; dataGridViewKurs.Columns[5].Width = 190;
            dataGridViewKurs.Columns["Prodoljitelnost"].DisplayIndex = 6; dataGridViewKurs.Columns[6].HeaderText = "Продолжительность"; dataGridViewKurs.Columns[6].Width = 160;
            dataGridViewKurs.Columns["Obem_auditornoi_nagruzki"].DisplayIndex = 7; dataGridViewKurs.Columns[7].HeaderText = "Объем аудиторной нагрузки"; dataGridViewKurs.Columns[7].Width = 150;
            dataGridViewKurs.Columns["Stoimost"].DisplayIndex = 8; dataGridViewKurs.Columns[8].HeaderText = "Стоимость"; dataGridViewKurs.Columns[8].Width = 130;
            dataGridViewKurs.Columns["Forma_obucheniya"].DisplayIndex = 9; dataGridViewKurs.Columns[9].HeaderText = "Форма обучения"; dataGridViewKurs.Columns[9].Width = 130;
            dataGridViewKurs.Columns["Data_nachala"].DisplayIndex = 10; dataGridViewKurs.Columns[10].HeaderText = "Дата начала"; dataGridViewKurs.Columns[10].Width = 130;
            dataGridViewKurs.Columns["Data_konca"].DisplayIndex = 11; dataGridViewKurs.Columns[11].HeaderText = "Дата окончания"; dataGridViewKurs.Columns[11].Width = 130;
        }

        private void dataGridViewKurs_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            textBoxCodeNaprav.Text = dataGridViewKurs.CurrentRow.Cells[1].Value.ToString();
            textBoxNazvan.Text = dataGridViewKurs.CurrentRow.Cells[2].Value.ToString();
            textBoxKateg.Text = dataGridViewKurs.CurrentRow.Cells[3].Value.ToString();
            textBoxCeli.Text = dataGridViewKurs.CurrentRow.Cells[4].Value.ToString();
            textBoxKrat.Text = dataGridViewKurs.CurrentRow.Cells[5].Value.ToString();
            textBoxProd.Text = dataGridViewKurs.CurrentRow.Cells[6].Value.ToString();
            textBoxObem.Text = dataGridViewKurs.CurrentRow.Cells[7].Value.ToString();
            textBoxCtoimiot.Text = dataGridViewKurs.CurrentRow.Cells[8].Value.ToString();
            textBoxForma.Text = dataGridViewKurs.CurrentRow.Cells[9].Value.ToString();
            textBoxDNachala.Text = dataGridViewKurs.CurrentRow.Cells[10].Value.ToString();
            textBoxDOkonch.Text = dataGridViewKurs.CurrentRow.Cells[11].Value.ToString();
            textBoxCodeKursa.Text = dataGridViewKurs.CurrentRow.Cells[0].Value.ToString();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void buttonRedact_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Update zapis set data_s=@b,data_po=@c,id_NaprStajirovki=@d,id_sotrudnika=@i,id_stajera=@f, Comment=@g  where id_zapisi=@a ", db.GetConnection());
            command.Parameters.Add("@a", SqlDbType.Int).Value = Convert.ToInt32(textBoxzapis.Text);
            command.Parameters.Add("@b", SqlDbType.Date).Value = Convert.ToString(textBoxS.Text);
            command.Parameters.Add("@c", SqlDbType.Date).Value = Convert.ToString(textBoxPo.Text);
            command.Parameters.Add("@d", SqlDbType.Int).Value = Convert.ToString(s);
            command.Parameters.Add("@i", SqlDbType.Int).Value = Convert.ToString(q);
            command.Parameters.Add("@f", SqlDbType.Int).Value = Convert.ToString(w);
            command.Parameters.Add("@g", SqlDbType.NVarChar).Value = Convert.ToString(textBoxComment.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            db.closeConnection();
            otobrZapis();
            MessageBox.Show("Данные сохранены!");
        }

        private void buttonRedact2_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Update Napravlenie_stajirovki set Nazvanie=@b,Trebovaniya=@c  where id_NaprStajirovki=@a ", db.GetConnection());
            command.Parameters.Add("@a", SqlDbType.Int).Value = Convert.ToInt32(textBoxCodeNapr.Text);
            command.Parameters.Add("@b", SqlDbType.NVarChar).Value = Convert.ToString(textBoxNaz.Text);
            command.Parameters.Add("@c", SqlDbType.NVarChar).Value = Convert.ToString(textBoxTreb.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            db.closeConnection();
            otobrNapr();
            MessageBox.Show("Данные сохранены!");
        }

        private void buttonDob_Click(object sender, EventArgs e)
        {
            DobNapr frm = new DobNapr();
            frm.Show();
            Hide();

        }
        
        private void buttonUdalit_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Delete from Napravlenie_stajirovki where id_NaprStajirovki=@a ", db.GetConnection());
            command.Parameters.Add("@a", SqlDbType.Int).Value = Convert.ToInt32(textBoxCodeNapr.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            db.closeConnection();
            otobrNapr();
        }

        private void buttonDobK_Click(object sender, EventArgs e)
        {
            DobKurs frm = new DobKurs();
            frm.Show();
            Hide();
        }

        private void buttonRedactK_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Update Kursi set Napravlenie_kursa=@m, Nazvanie=@a,Kategoriya_slushatelei=@b,Celi_programmi=@c, Kratkoe_soderjanie=@d, Prodoljitelnost=@e, Obem_auditornoi_nagruzki=@f, Stoimost=@g, Forma_obucheniya=@h, Data_nachala=@i, Data_konca=@j   where id_kursa=@k ", db.GetConnection());
            command.Parameters.Add("@m", SqlDbType.NVarChar).Value = Convert.ToInt32(textBoxCodeNaprav.Text);
            command.Parameters.Add("@a", SqlDbType.NVarChar).Value = Convert.ToString(textBoxNazvan.Text);
            command.Parameters.Add("@b", SqlDbType.NVarChar).Value = Convert.ToString(textBoxKateg.Text);
            command.Parameters.Add("@c", SqlDbType.NVarChar).Value = Convert.ToString(textBoxCeli.Text);
            command.Parameters.Add("@d", SqlDbType.NVarChar).Value = Convert.ToString(textBoxKrat.Text);
            command.Parameters.Add("@e", SqlDbType.Int).Value = Convert.ToInt32(textBoxProd.Text);
            command.Parameters.Add("@f", SqlDbType.Int).Value = Convert.ToInt32(textBoxObem.Text);
            command.Parameters.Add("@g", SqlDbType.Int).Value = Convert.ToInt32(textBoxCtoimiot.Text);
            command.Parameters.Add("@h", SqlDbType.NVarChar).Value = Convert.ToString(textBoxForma.Text);
            command.Parameters.Add("@i", SqlDbType.Date).Value = Convert.ToDateTime(textBoxDNachala.Text);
            command.Parameters.Add("@j", SqlDbType.Date).Value = Convert.ToDateTime(textBoxDOkonch.Text);
            command.Parameters.Add("@k", SqlDbType.Int).Value = Convert.ToInt32(textBoxCodeKursa.Text);

            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            db.closeConnection();
            otobrKurs();
            MessageBox.Show("Данные сохранены!");
            
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Delete from Kursi where id_kursa=@a ", db.GetConnection());
            command.Parameters.Add("@a", SqlDbType.Int).Value = Convert.ToInt32(textBoxCodeKursa.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            db.closeConnection();
            otobrKurs();
        }
        private void otobrStajirovki()
        {
            table5.Clear();
            SqlCommand command = new SqlCommand("select * from Napravlenie_stajirovki", db.GetConnection());
            adapter5.SelectCommand = command;
            adapter5.Fill(table5);
            db.openConnection();

            comboBox1.DataSource = table5.DefaultView;
            comboBox1.DisplayMember = "Nazvanie";
            comboBox1.ValueMember = "id_NaprStajirovki";

            db.closeConnection();

        }
        string s;
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            s = comboBox1.SelectedValue.ToString();
        }

        private void dataGridViewzapis_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void otobrStajeri1()
        {
            table6.Clear();
            SqlCommand command = new SqlCommand("Select id_stajera,Familia +' '+Imia+' '+Otchestvo as FIO from stajeri", db.GetConnection());
            adapter6.SelectCommand = command;
            adapter6.Fill(table6);
            db.openConnection();
            comboBox3.DataSource = table6.DefaultView;
            comboBox3.DisplayMember = "FIO";
            comboBox3.ValueMember = "id_stajera";
          
            db.closeConnection();
           
        }
        public void otobrSotr1()
        {
            table7.Clear();
            SqlCommand command7 = new SqlCommand("Select id_sotrudnika,Familia+' '+Imia+' '+Otchestvo as FIO from sotrudniki", db.GetConnection());
            adapter7.SelectCommand = command7;
            adapter7.Fill(table7);
            db.openConnection();
            comboBox2.DataSource = table7.DefaultView;
            comboBox2.DisplayMember = "FIO";
            comboBox2.ValueMember = "id_sotrudnika";

            db.closeConnection();

        }
        string q;
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            q = comboBox2.SelectedValue.ToString();
        }
        string w;
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            w = comboBox3.SelectedValue.ToString();
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonSohPas_Click(object sender, EventArgs e)
        {
            SqlCommand commandGetDocum = new SqlCommand($"select [foto_pasporta] from stajeri where id_stajera = @id_stajera", db.GetConnection());
            commandGetDocum.Parameters.Add("@id_stajera", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            db.openConnection();
            
            SqlDataReader reader = commandGetDocum.ExecuteReader();
            
                string path = Directory.GetCurrentDirectory() + "pasp.pdf";
                reader.Read();
                byte[] blob = new Byte[(reader.GetBytes(0, 0, null, 0, int.MaxValue))];
                reader.GetBytes(0, 0, blob, 0, blob.Length);
                db.closeConnection();
                FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                fileStream.Write(blob, 0, blob.Length);
                fileStream.Close();
                Process.Start(path);
           
            db.closeConnection();
        }

        private void buttonSohDip_Click(object sender, EventArgs e)
        {
            SqlCommand commandGetDocum = new SqlCommand($"select [skan_diploma] from stajeri where id_stajera = @id_stajera", db.GetConnection());
            commandGetDocum.Parameters.Add("@id_stajera", SqlDbType.Int).Value = Convert.ToInt32(textBoxCode.Text);
            db.openConnection();

            SqlDataReader reader = commandGetDocum.ExecuteReader();

            string path = Directory.GetCurrentDirectory() + "diplom.pdf";
            reader.Read();
            byte[] blob = new Byte[(reader.GetBytes(0, 0, null, 0, int.MaxValue))];
            reader.GetBytes(0, 0, blob, 0, blob.Length);
            db.closeConnection();
            FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            fileStream.Write(blob, 0, blob.Length);
            fileStream.Close();
            Process.Start(path);

            db.closeConnection();
        }
        public void otobrzayiavka()
        {
            table8.Clear();
            SqlCommand command3 = new SqlCommand("SELECT zapis_na_kurs.*,Kursi.Nazvanie as Название_курса,sotrudniki.Familia +' '+sotrudniki.Imia+' '+sotrudniki.Otchestvo as ФИО_Сотрудника from zapis_na_kurs,Kursi,sotrudniki where zapis_na_kurs.id_kursa=Kursi.id_kursa and zapis_na_kurs.id_sotrudnika=sotrudniki.id_sotrudnika ", db.GetConnection());
            adapter3.SelectCommand = command3;
            adapter3.Fill(table8);
            db.openConnection();
            this.dataGridViewZapisNaKurs.DataSource = table8;
            this.dataGridViewZapisNaKurs.Columns["Название_курса"].Width = 835;
            this.dataGridViewZapisNaKurs.Columns["ФИО_Сотрудника"].Width = 235;
            this.dataGridViewZapisNaKurs.Columns["id_Zapis_na_Kurs"].Visible = false;
            this.dataGridViewZapisNaKurs.Columns["id_kursa"].Visible = false;
            this.dataGridViewZapisNaKurs.Columns["id_sotrudnika"].Visible = false;
            db.closeConnection();
        }

            private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {

        }

        private void textBoxCeli_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridViewKurs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridViewZapisNaKurs_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            comboBoxNazv.SelectedValue = dataGridViewZapisNaKurs.CurrentRow.Cells[1].Value.ToString();
            comboBoxSotr.SelectedValue = dataGridViewZapisNaKurs.CurrentRow.Cells[2].Value.ToString();
        }
        public void otobrSotr2()
        {
            table9.Clear();
            SqlCommand command9 = new SqlCommand("Select id_sotrudnika,Familia+' '+Imia+' '+Otchestvo as FIO from sotrudniki", db.GetConnection());
            adapter9.SelectCommand = command9;
            adapter9.Fill(table9);
            db.openConnection();
            comboBoxSotr.DataSource = table9.DefaultView;
            comboBoxSotr.DisplayMember = "FIO";
            comboBoxSotr.ValueMember = "id_sotrudnika";

            db.closeConnection();
        }
            
        string p;
        private void comboBoxSotr_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            p = comboBoxSotr.SelectedValue.ToString();
        }

        public void otobrNazv1()
        {
            table10.Clear();
            SqlCommand command = new SqlCommand("select * from Kursi", db.GetConnection());
            adapter10.SelectCommand = command;
            adapter10.Fill(table10);
            db.openConnection();
            comboBoxNazv.DataSource = table10.DefaultView;
            comboBoxNazv.DisplayMember = "Nazvanie";
            comboBoxNazv.ValueMember = "id_kursa";
            db.closeConnection();
        }

        private void dataGridViewZapisNaKurs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridViewZapisNaKurs_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
      

        string u;
        private void comboBoxNazv_SelectedIndexChanged(object sender, EventArgs e)
        {
            u = comboBoxSotr.SelectedValue.ToString();
        }

        private void dataGridViewStajeri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBoxSohr_Click(object sender, EventArgs e)
        {
            {
                int kol = dataGridViewStajeri.Rows.Count;
                if (kol != 0)
                {
                    Microsoft.Office.Interop.Excel.Application ExcelApp =
                            new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel.Workbook ExcelWorkBook;
                    Microsoft.Office.Interop.Excel.Worksheet ExcelWorkSheet;
                    ExcelWorkBook = ExcelApp.Workbooks.Add(System.Reflection.Missing.Value);
                    ExcelWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)ExcelWorkBook.Worksheets.get_Item(1);
                    for (int i = 0; i < dataGridViewStajeri.ColumnCount; i++)
                    {
                        ExcelApp.Cells[1, i + 1] = Convert.ToString(dataGridViewStajeri.Columns[i].HeaderText);
                    }
                    for (int i = 0; i < dataGridViewStajeri.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridViewStajeri.ColumnCount; j++)
                        {
                            ExcelApp.Cells[i + 2, j + 1] = Convert.ToString(dataGridViewStajeri.Rows[i].Cells[j].Value);
                        }
                    }
                    ExcelApp.Visible = true;
                    ExcelApp.UserControl = true;
                }
                else
                {
                    MessageBox.Show("Для импорта данных из таблицы в Excel для начало заполните таблицу данными!");
                }
            }
        }
       

        private void pictureBoxPechat2_Click(object sender, EventArgs e)
        {
            {
                int kol = dataGridViewStajeri.Rows.Count;
                if (kol != 0)
                {
                    Microsoft.Office.Interop.Excel.Application ExcelApp =
                            new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel.Workbook ExcelWorkBook;
                    Microsoft.Office.Interop.Excel.Worksheet ExcelWorkSheet;
                    ExcelWorkBook = ExcelApp.Workbooks.Add(System.Reflection.Missing.Value);
                    ExcelWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)ExcelWorkBook.Worksheets.get_Item(1);
                    for (int i = 0; i < dataGridViewzapis.ColumnCount; i++)
                    {
                        ExcelApp.Cells[1, i + 1] = Convert.ToString(dataGridViewzapis.Columns[i].HeaderText);
                    }
                    for (int i = 0; i < dataGridViewzapis.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridViewzapis.ColumnCount; j++)
                        {
                            ExcelApp.Cells[i + 2, j + 1] = Convert.ToString(dataGridViewzapis.Rows[i].Cells[j].Value);
                        }
                    }
                    ExcelApp.Visible = true;
                    ExcelApp.UserControl = true;
                }
                else
                {
                    MessageBox.Show("Для импорта данных из таблицы в Excel для начало заполните таблицу данными!");
                }
            }
        }

        private void pictureBoxSohrEx3_Click(object sender, EventArgs e)
        {
            
                {
                int kol = dataGridViewStajeri.Rows.Count;
                if (kol != 0)
                {
                    Microsoft.Office.Interop.Excel.Application ExcelApp =
                            new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel.Workbook ExcelWorkBook;
                    Microsoft.Office.Interop.Excel.Worksheet ExcelWorkSheet;
                    ExcelWorkBook = ExcelApp.Workbooks.Add(System.Reflection.Missing.Value);
                    ExcelWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)ExcelWorkBook.Worksheets.get_Item(1);
                    for (int i = 0; i < dataGridViewStajirovki.ColumnCount; i++)
                    {
                        ExcelApp.Cells[1, i + 1] = Convert.ToString(dataGridViewStajirovki.Columns[i].HeaderText);
                    }
                    for (int i = 0; i < dataGridViewStajirovki.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridViewStajirovki.ColumnCount; j++)
                        {
                            ExcelApp.Cells[i + 2, j + 1] = Convert.ToString(dataGridViewStajirovki.Rows[i].Cells[j].Value);
                        }
                    }
                    ExcelApp.Visible = true;
                    ExcelApp.UserControl = true;
                }
                else
                {
                    MessageBox.Show("Для импорта данных из таблицы в Excel для начало заполните таблицу данными!");
                }
            }
        }

        private void pictureBoxSohrEx4_Click(object sender, EventArgs e)
        {
            {
                int kol = dataGridViewKurs.Rows.Count;
                if (kol != 0)
                {
                    Microsoft.Office.Interop.Excel.Application ExcelApp =
                            new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel.Workbook ExcelWorkBook;
                    Microsoft.Office.Interop.Excel.Worksheet ExcelWorkSheet;
                    ExcelWorkBook = ExcelApp.Workbooks.Add(System.Reflection.Missing.Value);
                    ExcelWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)ExcelWorkBook.Worksheets.get_Item(1);
                    for (int i = 0; i < dataGridViewKurs.ColumnCount; i++)
                    {
                        ExcelApp.Cells[1, i + 1] = Convert.ToString(dataGridViewKurs.Columns[i].HeaderText);
                    }
                    for (int i = 0; i < dataGridViewKurs.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridViewKurs.ColumnCount; j++)
                        {
                            ExcelApp.Cells[i + 2, j + 1] = Convert.ToString(dataGridViewKurs.Rows[i].Cells[j].Value);
                        }
                    }
                    ExcelApp.Visible = true;
                    ExcelApp.UserControl = true;
                }
                else
                {
                    MessageBox.Show("Для импорта данных из таблицы в Excel для начало заполните таблицу данными!");
                }
            }
        }

        private void pictureBoxSohrEx5_Click(object sender, EventArgs e)
        {          

            {
                int kol = dataGridViewZapisNaKurs.Rows.Count;
                if (kol != 0)
                {
                    Microsoft.Office.Interop.Excel.Application ExcelApp =
                            new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel.Workbook ExcelWorkBook;
                    Microsoft.Office.Interop.Excel.Worksheet ExcelWorkSheet;
                    ExcelWorkBook = ExcelApp.Workbooks.Add(System.Reflection.Missing.Value);
                    ExcelWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)ExcelWorkBook.Worksheets.get_Item(1);
                    for (int i = 0; i < dataGridViewZapisNaKurs.ColumnCount; i++)
                    {
                        ExcelApp.Cells[1, i + 1] = Convert.ToString(dataGridViewZapisNaKurs.Columns[i].HeaderText);
                    }
                    for (int i = 0; i < dataGridViewZapisNaKurs.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridViewZapisNaKurs.ColumnCount; j++)
                        {
                            ExcelApp.Cells[i + 2, j + 1] = Convert.ToString(dataGridViewZapisNaKurs.Rows[i].Cells[j].Value);
                        }
                    }
                    ExcelApp.Visible = true;
                    ExcelApp.UserControl = true;
                }
                else
                {
                    MessageBox.Show("Для импорта данных из таблицы в Excel для начало заполните таблицу данными!");
                }
            }
        }

        private void buttonVihod_Click(object sender, EventArgs e)
        {
            Authorization frm = new Authorization();
            frm.Show();
            Hide();
        }
    }
    }


