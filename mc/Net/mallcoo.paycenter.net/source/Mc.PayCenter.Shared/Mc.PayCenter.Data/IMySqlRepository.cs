using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    /// <summary>
    /// 仓储接口
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    public interface IMySqlRepository<T> where T : class
    {
        Task<bool> InsertAsync(T t, bool save = true);
        Task<bool> UpdateAsync(T t, bool save = true);
        Task<T> GetAsync(Expression<Func<T, bool>> predicate);

        Task<List<T>> GetListAsync(Expression<Func<T, bool>> predicate, Func<T, object> sort = null, bool isPage = false,
            int pageIndex = 1, int pageSize = 20);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="sort"></param>
        /// <param name="isPage"></param>
        /// <param name="pageIndex">从0开始</param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        List<T> GetList_Sync(Expression<Func<T, bool>> predicate, Func<T, object> sort, bool isPage = false, int pageIndex = 0, int pageSize = 20);
        /// <summary>
        /// 保存更改
        /// </summary>
        /// <returns></returns>
        Task<int> SaveChangesAsync();
        /// <summary>
        /// 保存更改
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        Task<int> SaveChangesAsync(CancellationToken token);

        /// <summary>
        /// 查询记录数
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        Task<long> CountAsync(Expression<Func<T, bool>> predicate);
    }
}
