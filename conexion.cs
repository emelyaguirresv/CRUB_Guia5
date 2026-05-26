using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guia5_5787726
{
    class conexion
    {
        //Parametros para cadena de conexión
        public string servidor, usuario, clave, db;
        public string cadena;
        //funcion que tendra la cadena de conexion
        public void conec()
        {
            servidor = "(localdb)\\MSSQLLocalDB";
            db = "DB_Avanzada";
        usuario= "sa";
            clave = "1234";
            cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
