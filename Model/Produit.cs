using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abdoul_Ibrahima_Josue_UA2.Model
{
    public class Produit
    {
        public int Id { get; set; }
        public required string Nom { get; set; }
        public required string Description { get; set; }
        public double Prix { get; set; }
    }
}

