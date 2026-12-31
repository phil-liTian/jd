using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 生成二维码任务数据表
    /// </summary>
    public class GenerateQRCodeRepository : MallSPBaseRepository_Mongo<GenerateQRCode, long>
    {
        #region 根据TicketID查询
        /// <summary>
        /// 根据TicketID查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async Task<List<GenerateQRCode>> GetByTicketID(long ticketID)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.SmallTicketQrCodeID), ticketID);
            return await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(GenerateQRCode.ID)));
        }

        #endregion

        #region 判断是否已经启动生成
        /// <summary>
        /// 判断是否已经启动生成
        /// </summary>
        /// <param name="ticketCodeID"></param>
        /// <param name="deliverPointID"></param>
        /// <returns></returns>
        public async Task<bool> SearchByTimeSlot(long ticketCodeID, long deliverPointID)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.SmallTicketQrCodeID), ticketCodeID) & Filter.Eq(nameof(GenerateQRCode.DeliveryPointID), deliverPointID);
            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                return true;
            }
            else
                return false;
        }
        #endregion

        #region 修改生成状态
        /// <summary>
        /// 修改生成状态
        /// </summary>
        /// <param name="ticketCodeID"></param>
        /// <param name="deliverPointID"></param>
        /// <returns></returns>
        public async Task<bool> ContinueGenerate(long ticketCodeID, long deliverPointID)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.SmallTicketQrCodeID), ticketCodeID) & Filter.Eq(nameof(GenerateQRCode.DeliveryPointID), deliverPointID);
            var update = Update.Set(nameof(GenerateQRCode.IsComplate), false).Set(nameof(GenerateQRCode.Status), ExportExcelStatus.Queue).Set(nameof(GenerateQRCode.IsBackGroudOpe), false).Set(nameof(GenerateQRCode.ErrCount), 0).Set(nameof(GenerateQRCode.Desc), "");
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update) != null);
        }
        #endregion 
    }
}
