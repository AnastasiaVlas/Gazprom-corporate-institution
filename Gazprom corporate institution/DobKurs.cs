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

namespace Gazprom_corporate_institution
{
    public partial class DobKurs : Form
    {
        DB db = new DB();
        public DobKurs()
        {
            InitializeComponent();
        }

        private void buttonDob_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Insert into Kursi(Napravlenie_kursa,Nazvanie,Kategoriya_slushatelei,Celi_programmi,Kratkoe_soderjanie,Prodoljitelnost,Obem_auditornoi_nagruzki,Stoimost,Forma_obucheniya,Data_nachala,Data_konca) values(@a,@b,@c,@d,@e,@f,@g,@h,@i,@j,@k) ; ", db.GetConnection());
            command.Parameters.Add("@a", SqlDbType.NVarChar).Value = Convert.ToString(textBoxCodeNaprav.Text);
            command.Parameters.Add("@b", SqlDbType.NVarChar).Value = Convert.ToString(textBoxNazvan.Text);
            command.Parameters.Add("@c", SqlDbType.NVarChar).Value = Convert.ToString(textBoxKateg.Text);
            command.Parameters.Add("@d", SqlDbType.NVarChar).Value = Convert.ToString(textBoxCeli.Text);
            command.Parameters.Add("@e", SqlDbType.NVarChar).Value = Convert.ToString(textBoxKrat.Text);
            command.Parameters.Add("@f", SqlDbType.Int).Value = Convert.ToInt32(textBoxProd.Text);
            command.Parameters.Add("@g", SqlDbType.Int).Value = Convert.ToInt32(textBoxObem.Text);
            command.Parameters.Add("@h", SqlDbType.Int).Value = Convert.ToInt32(textBoxCtoimiot.Text);
            command.Parameters.Add("@i", SqlDbType.NVarChar).Value = Convert.ToString(textBoxForma.Text);
            command.Parameters.Add("@j", SqlDbType.Date).Value = Convert.ToDateTime(textBoxDNachala.Text);
            command.Parameters.Add("@k", SqlDbType.Date).Value = Convert.ToDateTime(textBoxDOkonch.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            db.closeConnection();
            MessageBox.Show("Данные сохранены!");
           
        }

        private void textBoxKrat_TextChanged(object sender, EventArgs e)
        {

        }

        private void DobKurs_Load(object sender, EventArgs e)
        {

        }

        private void buttonVihod_Click(object sender, EventArgs e)
        {
            OcnoSotr frm = new OcnoSotr();
            frm.Show();
            Hide();
        }
    }
}
