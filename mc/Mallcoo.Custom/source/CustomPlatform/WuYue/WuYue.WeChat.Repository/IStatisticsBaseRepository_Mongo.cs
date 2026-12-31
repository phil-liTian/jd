using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Repository
{
    public interface IStatisticsBaseRepository_Mongo<TEntity>
    {
        Task<List<TEntity>> GetListAsync(List<long> mallIds, DateTime date);
        Task<List<TEntity>> GetListAsync(List<long> mallIds, DateTime startDate, DateTime endDate);
        Task<List<TEntity>> GetListAsync(long mallId, DateTime date);
        Task<List<TEntity>> GetListAsync(long mallId, DateTime startDate, DateTime endDate);
    }
}
