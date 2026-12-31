using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 查询领取记录
    /// </summary>
    public class PromotionUserReceiveDetailRepo : MallSPBaseRepository_Mongo<PromotionUserReceiveDetail, long>
    {
        #region 查询领取记录
        /// <summary>
        /// 查询领取记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="userName">用户名称</param>
        /// <param name="userMobile">用户手机号</param>
        /// <param name="receiveStatus">领取状态【1、领取中，2、成功；3、失败】</param>
        /// <param name="receiveStartTime">领取开始时间</param>
        /// <param name="receiveEndTime">领取结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<PromotionUserReceiveDetail>, long>> GetList(long mallID, long promotionID, string userName,
            string userMobile, int receiveStatus, DateTime? receiveStartTime, DateTime? receiveEndTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(Filter.Eq(x => x.MallID, mallID), Filter.Eq(x => x.PromotionID, promotionID));
            if (!string.IsNullOrEmpty(userMobile))
            {
                filter = Filter.And(filter, Filter.Eq(x => x.UserMobile, userMobile));
            }
            if (!string.IsNullOrEmpty(userName))
            {
                filter = Filter.And(filter, Filter.Eq(x => x.UserName, userName));
            }
            if (receiveStatus > 0)
            {
                switch (receiveStatus)
                {
                    case 1://领取中 包含排队中与处理中
                        filter = Filter.And(filter,
                                          Filter.Or(
                                            Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.Executing),
                                            Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.Queue)));
                        break;
                    case 2: // 成功
                        filter = Filter.And(filter, Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.Success));
                        break;
                    default: // 失败  
                        filter = Filter.And(filter,
                                          Filter.Or(
                                            Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.Failure),
                                            Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.PartSuccess)));
                        break;
                }
            }

            if (receiveStartTime.HasValue)
            {
                filter = Filter.And(filter,
                                  Filter.Gte(x => x.ReceiveTime, receiveStartTime.Value));
            }
            if (receiveEndTime.HasValue)
            {
                filter = Filter.And(filter,
                                  Filter.Lte(x => x.ReceiveTime, receiveEndTime.Value));
            }

            var count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return new Tuple<List<PromotionUserReceiveDetail>, long>(list, count);

        }

        #endregion

        public async Task<bool> IsExists(long mallID, long promotionID, string userName, string userMobile,
            int receiveStatus, DateTime? receiveStartTime, DateTime? receiveEndTime)
        {
            var filter = Filter.And(Filter.Eq(x => x.MallID, mallID), Filter.Eq(x => x.PromotionID, promotionID));
            if (!string.IsNullOrEmpty(userMobile))
            {
                filter = Filter.And(filter, Filter.Eq(x => x.UserMobile, userMobile));
            }
            if (!string.IsNullOrEmpty(userName))
            {
                filter = Filter.And(filter, Filter.Eq(x => x.UserName, userName));
            }
            if (receiveStatus > 0)
            {
                switch (receiveStatus)
                {
                    case 1://领取中 包含排队中与处理中
                        filter = Filter.And(filter,
                                          Filter.Or(
                                            Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.Executing),
                                            Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.Queue)));
                        break;
                    case 2: // 成功
                        filter = Filter.And(filter, Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.Success));
                        break;
                    default: // 失败  
                        filter = Filter.And(filter,
                                          Filter.Or(
                                            Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.Failure),
                                            Filter.Eq(x => x.ReceiveStatus, Mc.Mall.Enum.PromotionExecuteStatus.PartSuccess)));
                        break;
                }
            }

            if (receiveStartTime.HasValue)
            {
                filter = Filter.And(filter,
                                  Filter.Gte(x => x.ReceiveTime, receiveStartTime.Value));
            }
            if (receiveEndTime.HasValue)
            {
                filter = Filter.And(filter,
                                  Filter.Lte(x => x.ReceiveTime, receiveEndTime.Value));
            }

            return await base.ExistsAsync(filter: filter);

        }

    }
}
