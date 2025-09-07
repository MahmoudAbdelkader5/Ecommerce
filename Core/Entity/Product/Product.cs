using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity.Product
{
    public class Product :BaseEntity
    {
        public string name { get; set; }
        public string description { get; set; }
        public decimal salary { get; set; }
        protected int categoryId { get; set; }
        [ForeignKey(nameof(categoryId))]

        protected virtual Category category { get; set; }
        protected virtual List<Product> photos { get; set; }


    }
}
