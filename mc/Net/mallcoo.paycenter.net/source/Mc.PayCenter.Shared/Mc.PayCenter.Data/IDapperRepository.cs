using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    public interface IDapperRepository<T> where T:class
    {
        Task<T> GetAsync<TKey>(TKey id);
        Task<bool> UpdateAsync(T t);
        Task<bool> InsertAsync(T t);
        Task<IEnumerable<T>> GetPage(string fields,string whereSql,string sort , object paramer, int pageSize,int pageIndex);
    }
}
