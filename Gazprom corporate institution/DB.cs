using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Gazprom_corporate_institution
{
    internal class DB
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAURA\SQLEXPRESS;Initial Catalog=GazpromCI;Integrated Security=True");
    
    public void openConnection()
    {
        if (con.State == System.Data.ConnectionState.Closed)
        {
            con.Open();
        }
    }
    public void closeConnection()
    {
        if (con.State == System.Data.ConnectionState.Open)
        {
            con.Close();
        }
    }
    public SqlConnection GetConnection()
    {
        return con;
    }
}
}
