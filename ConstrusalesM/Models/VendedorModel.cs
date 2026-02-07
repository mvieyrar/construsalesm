using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Models
{
    public class VendedorModel
    {
        [PrimaryKey, AutoIncrement]
        public int ven_id { get; set; }

        public string ven_nombre { get; set; }

        public string ven_paterno { get; set; }

        public string ven_materno { get; set; }

        public int? ven_sucursalsuc_id { get; set; }

        public string ven_rol { get; set; }

        public int ven_clave_empleado { get; set; }

        public string ven_clave_agente { get; set; }

        public bool ven_estatus { get; set; }

        public double ven_objetivo { get; set; }
    }
}
