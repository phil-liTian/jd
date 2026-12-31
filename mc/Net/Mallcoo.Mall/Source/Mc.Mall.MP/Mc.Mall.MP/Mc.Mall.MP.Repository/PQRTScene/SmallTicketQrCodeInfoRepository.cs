using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 小票二维码详细
    /// </summary>
    public class SmallTicketQrCodeInfoRepository : MallSPBaseRepository_Mongo<SmallTicketQrCodeInfo, string>
    {

        #region 通过小票ID查询是否已经生成
        /// <summary>
        /// 通过小票ID查询是否已经生成
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async Task<Tuple<long, bool>> GetByTicketIDIsDown(long ticketID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketID) & Filter.Eq(nameof(SmallTicketQrCodeInfo.IsGeneratePDF), true);
            long count = await base.CountAsync(filter: filter, limit: 2);
            return new Tuple<long, bool>(ticketID, (count > 0));
        }
        #endregion

        #region 判断数据是否存在
        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async Task<bool> GetByTicketID_IsDL(long ticketID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketID);
            return (await base.CountAsync(filter: filter, limit: 2)) > 0;
        }
        #endregion

        #region 返回已生存的数量与已打印的数量
        /// <summary>
        /// 返回已生存的数量与已打印的数量
        /// </summary>
        /// <param name="dpID"></param>
        /// <returns></returns>
        public async Task<Tuple<long, long>> GetByDPIDAIsGeneTrue(long dpID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.DeliveryPointID), dpID);
            var filter1 = filter & Filter.Eq(nameof(SmallTicketQrCodeInfo.IsGeneratePDF), true);
            long count = await base.CountAsync(filter: filter);
            long count1 = await base.CountAsync(filter: filter1);
            return new Tuple<long, long>(count, count1);
        }
        #endregion


    }
}
