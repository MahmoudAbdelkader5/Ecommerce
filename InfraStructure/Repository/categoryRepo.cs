using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfraStructure.Repository
{
   public class categoryRepo : GenericRepo<Core.Entity.Product.Category>, Core.interfaces.Icategory
    {
        public categoryRepo(InfraStructure.Data.AppDbContext appContext) : base(appContext)
        {
        }
    }
}
