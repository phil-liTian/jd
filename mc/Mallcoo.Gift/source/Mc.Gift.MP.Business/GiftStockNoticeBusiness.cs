using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Business
{
    public class GiftStockNoticeBusiness
    {
        private static GiftStockNoticeRepo giftStockNoticeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftStockNoticeRepo>();
            }
        }

        /// <summary>
        /// 获取礼品配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<GiftStockNotice>> GetNoticeList(long mallID,long giftID)
        {
            return await giftStockNoticeRepo.GetListAsync(e=>e.MallID == mallID && e.GiftID == giftID 
                    && e.ArrivalNoticeStatus == Enum.ArrivalNoticeStatus.UnNotice);
        }

        /// <summary>
        /// 批量更新通知状态
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static async Task UpdateNoticeStatusByIds(List<long> list)
        {
            var updator = Builders<GiftStockNotice>.Update.Set(e=>e.ArrivalNoticeStatus, Enum.ArrivalNoticeStatus.Noticed);
            await giftStockNoticeRepo.UpdateManyAsync(GiftStockNoticeRepo.Filter.Where(e=>list.Contains(e.ID)),updator);
        }
    }
}
