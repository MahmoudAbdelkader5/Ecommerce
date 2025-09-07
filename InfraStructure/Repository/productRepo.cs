using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfraStructure.Repository
{
   public class productRepo : GenericRepo<Core.Entity.Product.Product>, Core.interfaces.iproduct
    {
        public productRepo(InfraStructure.Data.AppDbContext appContext) : base(appContext)
        {
        }
    }
    
}
