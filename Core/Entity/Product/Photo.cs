using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entity.Product
{
    public class Photo : BaseEntity
    {
        public string productName { get; set; }
        public int productId { get; set; }
        [ForeignKey(nameof(productId))]
        public virtual Product product { get; set; }

    }
}
