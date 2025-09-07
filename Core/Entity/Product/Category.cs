using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity.Product
{
   public class Category : BaseEntity
    {
        public string name { get; set; }
        public string description { get; set; }
        public  ICollection<Product> products = new HashSet<Product>();

    }
}
