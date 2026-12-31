using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 投放点
    /// </summary>
    public class DeliveryPointRepositoryAsync : MallSPBaseRepository_Mongo<DeliveryPoint, long>
    {
        #region 根据商场ID与投放点名称查询二维码ID
        /// <summary>
        /// 根据商场ID与投放点名称查询二维码ID
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="name">投放点名称</param>
        /// <returns></returns>
        public async Task<List<long>> GetSTQCIDListByName(long mallid, string name)
        {
            var filter = Filter.Eq(nameof(DeliveryPoint.MallID), mallid) & Filter.Eq(nameof(DeliveryPoint.ThirdPartyName), name);
            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                return list.Select(o => o.SmallTicketQrCodeID).ToList();
            }
            else
            {
                return new List<long>();
            }
        }
        #endregion

        #region 根据小票二维码IDList查询投放点信息
        /// <summary>
        /// 根据小票二维码IDList查询投放点信息
        /// </summary>
        /// <param name="idlist">小票二维码IDList</param>
        /// <returns></returns>
        public async Task<List<DeliveryPoint>> GetByTicketIDList(List<long> idlist)
        {
            var filter = Filter.In(nameof(DeliveryPoint.SmallTicketQrCodeID), idlist);
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 根据二维码ID查询投放点信息
        /// <summary>
        /// 根据二维码ID查询投放点信息
        /// </summary>
        /// <param name="stqcID"></param>
        /// <returns></returns>
        public async Task<List<DeliveryPoint>> GetListByStqcID(long stqcID)
        {
            var filter = Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);
            return await base.GetListAsync(filter: filter);
        }
        #endregion

        #region 分页查询
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="stqcID">小票二维码ID</param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<DeliveryPoint>, long>> GetList(long stqcID, int skip = 0, int limit = 10)
        {
            var filter = Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, skip: skip, limit: limit, sort: Sort.Ascending(nameof(DeliveryPoint.ID)));
            return new Tuple<List<DeliveryPoint>, long>(list, count);
        }
        #endregion

    }
}
