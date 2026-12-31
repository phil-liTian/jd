using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.MP.Repository;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.MP.Business
{
    /// <summary>
    /// 分账业务逻辑
    /// </summary>
    public class ShareProfitBusiness
    {
        private static TuanShareDetailRepository TuanShareDetailRep => GlobalAppContext.ServiceProvider.GetRequiredService<TuanShareDetailRepository>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="beginOrderTime"></param>
        /// <param name="endOrderTime"></param>
        /// <param name="beginPayTime"></param>
        /// <param name="endPayTime"></param>
        /// <param name="beginShareSuccessTime"></param>
        /// <param name="endShareSuccessTime"></param>
        /// <param name="tuanId"></param>
        /// <param name="tuanOrderId"></param>
        /// <param name="userMobile"></param>
        /// <param name="shareStatus"></param>
        /// <param name="withdrawStatus"></param>
        /// <param name="couponStatus"></param>
        /// <param name="tuanShareOrderId"></param>
        /// <param name="userId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<TuanShareDetail>, long>> GetShareList(long mallID, string beginOrderTime, string endOrderTime, string beginPayTime, string endPayTime,
            string beginShareSuccessTime, string endShareSuccessTime, string tuanId, string tuanOrderId, string userMobile,
            string shareStatus, string withdrawStatus, string couponStatus, string tuanShareOrderId, string userId, int pageIndex, int pageSize)
        {
            var tuple = await TuanShareDetailRep.GetShareList(mallID, beginOrderTime, endOrderTime, beginPayTime, endPayTime, beginShareSuccessTime, endShareSuccessTime, tuanId, tuanOrderId, userMobile, shareStatus,
                withdrawStatus, couponStatus, tuanShareOrderId, userId, pageIndex, pageSize);
            Tuple<List<TuanShareDetail>, long> res = new Tuple<List<TuanShareDetail>, long>(tuple.Item1, tuple.Item2);
            return res;
        }
    }
}
