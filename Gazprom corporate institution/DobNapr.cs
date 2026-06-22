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
    public partial class DobNapr : Form
    {
        DB db = new DB();
        public DobNapr()
        {
            InitializeComponent();
        }

        private void buttonDob_Click(object sender, EventArgs e)
        {
           
        }

        private void buttonDob_Click_1(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Insert into Napravlenie_stajirovki(Nazvanie,Trebovaniya) values(@b,@c) ; ", db.GetConnection());
            command.Parameters.Add("@b", SqlDbType.NVarChar).Value = Convert.ToString(textBoxNaz.Text);
            command.Parameters.Add("@c", SqlDbType.NVarChar).Value = Convert.ToString(textBoxTreb.Text);
            db.openConnection();
            SqlDataReader sqlDataReader = command.ExecuteReader();
            db.closeConnection();
            MessageBox.Show("Данные сохранены!");
        }

        private void buttonVihod_Click(object sender, EventArgs e)
        {
            OcnoSotr frm = new OcnoSotr();
            frm.Show();
            Hide();
        }
    }
}
