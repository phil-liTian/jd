using Mallcoo.Mall.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Repository
{
    /// <summary>
    /// 小票二维码详细仓储【异步】
    /// </summary>
    public class SmallTicketQrCodeInfoRepository : MallSPBaseRepository_Mongo<SmallTicketQrCodeInfo, string>
    {
        #region 通过投放ID查询
        /// <summary>
        /// 根据投放ID查询
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public async Task<long> GetByPointID(long pointID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.DeliveryPointID), pointID);
            return await base.CountAsync(filter: filter);
        }
        #endregion

        #region 查询最近一次生成的记录
        /// <summary>
        /// 查询最近一次生成的记录
        /// </summary>
        /// <param name="pointID">投放点ID</param>
        /// <param name="seconds">时间间隔(秒)</param>
        /// <returns></returns>
        public async Task<bool> GetCreateTimeByPointID(long pointID, DateTime time)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.DeliveryPointID), pointID);
            /*var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(SmallTicketQrCodeInfo.ID)), limit: 10);
            if (list != null && list.Count > 0)
            {
                var En = list[0];
                if (En.CreateTime < time)
                {
                    return true;
                }
            }*/
            var infoEn = await base.GetAsync(filter: filter, projection: Projection.Include(x => x.CreateTime).Include(x => x.ID), sort: Sort.Descending(x => x.ID));
            if(infoEn != null && !string.IsNullOrEmpty(infoEn.ID))
            {
                if (infoEn.CreateTime < time)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion

    }

    /// <summary>
    /// 小票二维码详细仓储【同步】
    /// </summary>
    public class SmallTicketQrCodeInfoSyncRepository : MallSPBaseRepositorySync_Mongo<SmallTicketQrCodeInfo, string>
    {
        #region 根据投放ID查询
        /// <summary>
        /// 根据投放ID查询
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public long GetByPointID_Sync(long pointID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.DeliveryPointID), pointID);
            return base.Count(filter: filter);
        }
        #endregion

        #region 根据小票ID查询
        /// <summary>
        /// 根据小票ID查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public List<SmallTicketQrCodeInfo> GetByTicketID_Sync(long ticketID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketID);
            return base.GetList(filter: filter);
        }
        #endregion

        #region 把下载的数据变为已下载
        /// <summary>
        /// 把下载的数据变为已下载
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public bool ModifyIsGeneratePDF_Sync(List<string> idList)
        {
            var filter = Filter.In(nameof(SmallTicketQrCodeInfo.ID), idList);
            var update = Update.Set(nameof(SmallTicketQrCodeInfo.IsGeneratePDF), true);
            return base.UpdateMany(filter: filter, update: update) != null;
        }
        #endregion

    }

}
