using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConstrusalesM.Models
{
    public class NoticiaModel
    {
        public int id { get; set; }
        public string title { get; set; }
        public string isbn { get; set; }
        public int pageCount { get; set; }
        public List<string> authors { get; set; }
    }
}
