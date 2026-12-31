using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Mongo.FundOversea
{

    [DependencyIoc(typeof(IFundOverseaRecordRepository))]
    public class FundOverseaRecordRepository : PayCenterBaseRepository<FundOverseaRecord, string>, IFundOverseaRecordRepository
    {
        /// <summary>
        /// 根据业务出境单号获取资金出境单申请记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaRecord>> GetListByfundOverseaOrderNos(long mallId, List<string> fundOverseaOrderNos)
        {
            return await this.GetListAsync(l => fundOverseaOrderNos.Contains(l.FundOverseaOrderNo) && l.MallId == mallId);
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mchId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="orderNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<Tuple<List<FundOverseaRecord>, long>> GetRecordListByMchIdAndTime(long mallId, long mchId, string beginTime, string endTime, int pageIndex, int pageSize = 10, string FundOverseaOrderNo = "",
       FundOverseaOrderState status = FundOverseaOrderState.None)
        {
            var filter = Filter.Where(p => p.MallId == mallId && p.MchId == mchId);
            if (!string.IsNullOrEmpty(FundOverseaOrderNo))
            {
                filter = filter & Filter.Where(p => p.FundOverseaOrderNo == FundOverseaOrderNo);
            }

            if (!string.IsNullOrEmpty(beginTime))
            {
                filter = filter & Filter.Where(p => p.CreateTime > DateTime.Parse(beginTime + " 00:00:00"));
            }
            if (!string.IsNullOrEmpty(endTime))
            {
                filter = filter & Filter.Where(p => p.CreateTime <= DateTime.Parse(endTime + " 23:59:59"));
            }

            if (status != FundOverseaOrderState.None)
            {
                filter = filter & Filter.Where(p => p.Status == status);
            }

            long count = await base.CountAsync(filter);
            var sort = Sort.Descending(nameof(FundOverseaRecord.CreateTime));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<FundOverseaRecord>, long>(list, count);
        }
    }
}
