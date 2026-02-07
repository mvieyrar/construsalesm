using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Models
{
    public class ContactoModel
    {

        [PrimaryKey, AutoIncrement]
        public int con_id { get; set; }

        public string con_nombre { get; set; }

        public string con_paterno { get; set; }

        public string con_materno { get; set; }

        public string? con_empresa { get; set; }

        public int? con_regionreg_id { get; set; }

        public string con_red_social { get; set; }

        public string con_genero { get; set; }


        public bool con_disponibilidad_matutino { get; set; }

        public bool con_disponibilidad_vespertino { get; set; }


        public DateTime con_fecha_creacion { get; set; }

        public double con_peso { get; set; }

        public string? con_comentario { get; set; }

        public bool con_estatus { get; set; }

    }
}
