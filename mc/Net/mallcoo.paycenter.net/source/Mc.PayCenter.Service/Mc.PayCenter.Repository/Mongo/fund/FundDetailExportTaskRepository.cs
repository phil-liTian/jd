using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys.Fund;
using Mc.PayCenter.Entity.Fund;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{

    [DependencyIoc(typeof(IFundDetailExportTaskRepository))]
    public class FundDetailExportTaskRepository : PayCenterBaseRepository<FundDetailExportTask, long>, IFundDetailExportTaskRepository
    {
        /// <summary>
        /// 获取交易账单获取记录
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<FundDetailExportTask>> GetTradeBillAcquireRecord(long shopId, long mallId, int channel, int pageSize, int pageIndex)
        {
            var filter = Filter.Eq(nameof(FundDetailExportTask.ShopId), shopId)
                    & Filter.Eq(nameof(FundDetailExportTask.MallId), mallId)
                    & Filter.Eq(nameof(FundDetailExportTask.Channel), channel); ;
            var sort = Sort.Descending(nameof(FundDetailExportTask.ID));
            return await this.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
        }
    }
}
