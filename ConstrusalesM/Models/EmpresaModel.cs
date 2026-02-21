using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Models
{
    public class EmpresaModel
    {
        [PrimaryKey, AutoIncrement]
        public int emp_id { get; set; }

        public string emp_nombre { get; set; }

        public string emp_tipo { get; set; }

        public string emp_pais { get; set; }

        public string emp_cp { get; set; }

        public string emp_poblacion { get; set; }


        public string emp_provincia { get; set; }

        public string emp_direccion { get; set; }

        public string emp_telefono { get; set; }

        public string? emp_observaciones { get; set; }


        public int? emp_clasificacioncla_id { get; set; }

        public string? emp_web { get; set; }

        public double emp_latitud { get; set; }

        public double emp_longitud { get; set; }

        public DateTime emp_fecha_creacion { get; set; }


        public bool emp_estatus { get; set; }


    }
}
