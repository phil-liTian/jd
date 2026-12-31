using Mc.Tuan.BaseRepository.EntityFramework;
using Mc.Tuan.BaseRepository.EntityFramework.Config;
using Mc.Tuan.Entity.Market;
using Mc.Tuan.Util;
using MySqlEFConfigruration = MySql.Data.MySqlClient.MySqlConfiguration;

namespace Mc.Tuan.MP.Repository
{

    /// <summary>
    /// 营销活动基础订单表仓储
    /// </summary>
    [DependencyIoc(typeof(MarketOrderRecordRepository))]
    public class MarketOrderRecordRepository : EFRepositoryBase<MarketOrderRecord, MarketOrderRecordConfig>
    {

        /// <summary>
        /// 获取营销活动基本订单
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MarketOrderRecord>> GetList(int pageIndex, int pageSize)
        {
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;

                IQueryable<MarketOrderRecord> iQueryable = dbSet.Where(x => x.ID >0);
                var list = iQueryable.OrderBy(o => o.ID).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return list;
            }
        }


    }
}
