using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    public interface ICommonRepository
    {
        bool Insert(params object[] objs);

        Task<bool> InsertAsync(params object[] objs);

        bool InsertAndUpdate(object toInsert, object toUpdate);

        Task<bool> InsertAndUpdateAsync(object toInsert, object toUpdate);

        bool InsertAndUpdates(object[] toInserts, object[] toUpdates);

        Task<bool> InsertAndUpdatesAsync(object[] toInserts, object[] toUpdates);

        bool Update(params object[] objs);

        Task<bool> UpdateAsync(params object[] objs);
    }
}
