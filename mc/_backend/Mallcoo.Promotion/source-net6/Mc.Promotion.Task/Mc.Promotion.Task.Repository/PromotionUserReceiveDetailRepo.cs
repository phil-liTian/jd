using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 用户领取详细记录表
    /// </summary>
    public class PromotionUserReceiveDetailRepo : MallSPBaseRepository_Mongo<PromotionUserReceiveDetail, long>
    {
        #region 查询导出数量
        /// <summary>
        /// 查询导出数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="userName">用户名称</param>
        /// <param name="userMobile">用户手机号</param>
        /// <param name="receiveStatus">领取状态</param>
        /// <param name="receiveStartTime">领取开始时间</param>
        /// <param name="receiveEndTime">领取结束时间</param>
        /// <returns></returns>
        public async Task<long> GetExportReceiveCount(long mallID, long promotionID, string userName, string userMobile,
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
                                            Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Executing),
                                            Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Queue)));
                        break;
                    case 2: // 成功
                        filter = Filter.And(filter, Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Success));
                        break;
                    default: // 失败  
                        filter = Filter.And(filter,
                                          Filter.Or(
                                            Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Failure),
                                            Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.PartSuccess)));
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

            return await base.CountAsync(filter: filter);
        }

        #endregion 
        #region 查询导出数据
        /// <summary>
        /// 查询导出数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="userName">用户名称</param>
        /// <param name="userMobile">用户手机号</param>
        /// <param name="receiveStatus">领取状态</param>
        /// <param name="receiveStartTime">领取开始时间</param>
        /// <param name="receiveEndTime">领取结束时间</param>
        /// <returns></returns>
        public async Task<List<PromotionUserReceiveDetail>> GetExportReceiveList(long mallID, long promotionID, string userName, string userMobile,
            int receiveStatus, DateTime? receiveStartTime, DateTime? receiveEndTime, int pageIndex = 1, int pageSize = 10)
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
                                            Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Executing),
                                            Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Queue)));
                        break;
                    case 2: // 成功
                        filter = Filter.And(filter, Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Success));
                        break;
                    default: // 失败  
                        filter = Filter.And(filter,
                                          Filter.Or(
                                            Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Failure),
                                            Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.PartSuccess)));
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

            //return await base.GetListAsync(filter: filter,sort:Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            //去掉分页查询直接查询所有
            return await base.GetListAsync(filter: filter);
        }

        #endregion 
    }
}
