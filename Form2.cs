using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Guia5_5787726
{
    public partial class Form2 : Form
    {
        //Variables
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;
        public Form2()
        {
            InitializeComponent();
            //Objeto de conexión
            conexion cn = new conexion();
            //Acceso a la funcion conec de la clase conexion
            cn.conec();
            //Varible para la cadena de conexion
            sCn = cn.cadena;
            //Conexion
            conn = new SqlConnection(sCn);
        }

        private void btnIngresarC_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                //Variable insertar
                string insertCliente;
                insertCliente = "INSERT INTO CLIENTES(NombreCliente)";
                insertCliente += "VALUES (@nombreCliente)";
                insert1 = new SqlCommand(insertCliente, conn);
                insert1.Parameters.Add(
                new SqlParameter("@nombreCliente", SqlDbType.VarChar));
                insert1.Parameters["@nombreCliente"].Value = txtClientes.Text;
                insert1.ExecuteNonQuery();
                txtClientes.Clear();
                MessageBox.Show("Registro ingresado ... ", "Ingresar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                conn.Close();
            }
            catch 
            {
                MessageBox.Show("El registro no fue ingresado ... ", "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
            }

        private void btnLimpiarC_Click(object sender, EventArgs e)
        {
            txtClientes.Clear();
        }

        private void btnVolverC_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
