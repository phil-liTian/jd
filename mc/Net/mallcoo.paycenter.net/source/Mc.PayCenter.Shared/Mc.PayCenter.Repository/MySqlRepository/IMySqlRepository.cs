using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.MySqlRepository
{
    /// <summary>
    /// 仓储接口
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    public interface IMySqlRepository<T> where T : class
    {
        Task<bool> InsertAsync(T t);
        Task<bool> UpdateAsync(T t);
        Task<T> GetAsync(Expression<Func<T, bool>> predicate);

        Task<List<T>> GetListAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>,IOrderedQueryable<T>> orderby, bool isPage = false,
            int pageIndex = 1, int pageSize = 20);

        Task<long> CountAsync(Expression<Func<T, bool>> predicate);
    }
}
