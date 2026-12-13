using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System.Globalization;
using System.Threading.Tasks;
using System.Data;
namespace PymeSoft
{
    class miclase
    {
     
        public static string conexion = "server=127.0.0.1;userid=root;password=rootroot;database=pymesoft";
        public static MySqlConnection con;
        /// <summary>
        /// Permite usar la capa de datos en pruebas o vistas previas sin abrir MessageBox.
        /// </summary>
        public static bool Silencioso = false;
        public DataTable dt = new DataTable();
        public void conectarse()
        {
            try
            {
                con = new MySqlConnection();
                con.ConnectionString = conexion;
                if (con.State == ConnectionState.Closed)
                    con.Open();
            }
            catch (Exception ex)
            {
                if (!Silencioso)
                    MessageBox.Show(ex.Message);
            }
        }
        public DataTable Desplegar(string CadMySql)
        {
            try
            {
                dt = new DataTable();
                conectarse();
                MySqlCommand cmd = new MySqlCommand(CadMySql, con);
                MySqlDataAdapter mysqldt = new MySqlDataAdapter(cmd);
                mysqldt.Fill(dt);
            }
            catch (Exception ex)
            {
                if (!Silencioso)
                    MessageBox.Show(ex.Message);
            }
            return dt;
        }
        public void Ejecutar(string Cadena)
        {
            try
            {
                conectarse();
                MySqlCommand cmd = new MySqlCommand(Cadena, con);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                if (!Silencioso)
                    MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Ejecuta un INSERT y devuelve el id generado. Usa la misma conexión,
        /// así que es seguro para luego relacionar tablas.
        /// </summary>
        public int Insertar(string cadena)
        {
            try
            {
                conectarse();
                MySqlCommand cmd = new MySqlCommand(cadena, con);
                cmd.ExecuteNonQuery();
                return Convert.ToInt32(cmd.LastInsertedId);
            }
            catch (Exception ex)
            {
                if (!Silencioso)
                    MessageBox.Show(ex.Message);
                return 0;
            }
        }
        public int ListaListaGuardar(string tabla, List<string> campos, List<string> valores)
        {
            try
            {
                dt.Reset();
                DataTable d = Desplegar("SELECT * FROM " + tabla + " WHERE " + campos[0] + "='" + valores[0] + "'");
                string cadena = "";
                int id;
                if (d.Rows.Count < 1)
                {
                    cadena = "SELECT " + campos[0] + " FROM " + tabla + " WHERE ";
                    for (int i = 0; i < campos.Count; i++)
                        cadena += (i == 0 ? "" : " AND ") + campos[i] + "='" + valores[i] + "'";
                    conectarse();
                    MySqlCommand m = new MySqlCommand(cadena, con);
                    MySqlDataAdapter mysqldt1 = new MySqlDataAdapter(m);
                    mysqldt1.Fill(dt);

                    if (dt.Rows.Count > 0)
                        id = int.Parse(dt.Rows[0][0].ToString());
                    else
                    {
                        cadena = "INSERT INTO " + tabla + " VALUES(";
                        for (int i = 0; i < valores.Count; i++)
                        {
                            cadena += (i == 0 ? "NULL" : "'" + valores[i] + "'");
                            if (i < valores.Count - 1)
                                cadena += ", ";
                        }
                        cadena += ")";
                    }
                }
                else
                {
                    cadena = "UPDATE " + tabla + " SET ";
                    for (int i = 1; i < campos.Count; i++)
                    {
                        cadena += campos[i] + "='" + valores[i] + "'";
                        if (i < campos.Count - 1)
                            cadena += ", ";
                    }
                    cadena += " WHERE " + campos[0] + "='" + valores[0] + "'";
                }

                conectarse();
                MySqlCommand cmd = new MySqlCommand(cadena, con);
                cmd.ExecuteNonQuery();
                cadena = "SELECT " + campos[0] + " FROM " + tabla + " WHERE ";
                for (int i = 1; i < campos.Count; i++)
                    cadena += (i == 1 ? "" : " AND ") + campos[i] + "='" + valores[i] + "'";
                conectarse();
                MySqlCommand cm = new MySqlCommand(cadena, con);
                MySqlDataAdapter mysqldt = new MySqlDataAdapter(cm);
                mysqldt.Fill(dt);
                id = int.Parse(dt.Rows[0][0].ToString());
                return id;
            }
            catch (Exception ex)
            {
                if (!Silencioso)
                    MessageBox.Show(ex.Message);
                return 0;
            }
        }
        public static int FolioSiguiente(String campo, string tabla)
        {
            using (MySqlConnection cnn = new MySqlConnection(conexion))
            using (MySqlCommand cmd = new MySqlCommand("Select max(" + campo + ")+1 as foli from " + tabla, cnn))
            {
                cnn.Open();
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.HasRows)
                        while (dr.Read())
                        {
                            try
                            {
                                return
                                    Int32.Parse(dr["foli"].ToString());
                            }
                            catch
                            {
                                return 1;
                            }
                        }
                }
            }
            return 1;
        }
     public static void SoloNumeros(KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar)&&!char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
     public static void SoloCaracteres(KeyPressEventArgs e)
     {
         if (!char.IsControl(e.KeyChar) && char.IsDigit(e.KeyChar))
             e.Handled = true;
     }
      public static void  SoloNumerosPD(KeyPressEventArgs e)
        {
            CultureInfo cc = System.Threading.Thread.CurrentThread.CurrentCulture;
            if (!char.IsControl(e.KeyChar)&&!char.IsDigit(e.KeyChar)&&e.KeyChar.ToString()!=cc.NumberFormat.NumberDecimalSeparator)
            {
            e.Handled = true;
            }
        }

    }
}
