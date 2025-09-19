using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba1SultanovaED
{
    public class Product
    {
        public string Name { get; set; }
        public decimal PriceRub { get; set; }
        public string Manufacturer { get; set; }

        public Product(string name, decimal priceRub, string manufacturer)
        {
            Name = name;
            PriceRub = priceRub;
            Manufacturer = manufacturer;
        }
    }
}
