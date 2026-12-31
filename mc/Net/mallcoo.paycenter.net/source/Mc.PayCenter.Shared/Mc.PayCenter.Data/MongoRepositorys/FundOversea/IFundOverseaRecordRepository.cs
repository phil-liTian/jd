using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum.FundOversea;

namespace Mc.PayCenter.Data.MongoRepositorys
{

    /// <summary>
    /// 资金出境申请记录仓储
    /// </summary>
    public interface IFundOverseaRecordRepository : IMongoRepository<FundOverseaRecord, string>
    {

        /// <summary>
        /// 根据业务出境单号获取资金出境单申请记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<FundOverseaRecord>> GetListByfundOverseaOrderNos(long mallId, List<string> fundOverseaOrderNos);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mchId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="FundOverseaOrderNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<Tuple<List<FundOverseaRecord>, long>> GetRecordListByMchIdAndTime(long mallId, long mchId, string beginTime, string endTime, int pageSize, int pageIndex, string FundOverseaOrderNo = "",
         FundOverseaOrderState status = FundOverseaOrderState.None);
    }
}
