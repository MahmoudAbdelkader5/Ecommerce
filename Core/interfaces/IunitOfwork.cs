using Core.Entity;
using Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.core.Repository
{
    public interface IunitOfwork :IAsyncDisposable
    {
        IGenericRepo<T> Repositary<T>()where T:BaseEntity;
        Task<int> CompleteAsyn();

    }
}
