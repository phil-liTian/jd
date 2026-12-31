using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using Mc.Tuan.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 用户领取详细记录表
    /// </summary>
    public class PromotionUserReceiveDetailRepo : MallSPBaseRepository_Mongo<PromotionUserReceiveDetail, long>
    {
        #region 修改用户领取详细记录
        /// <summary>
        /// 修改用户领取详细记录修改
        /// </summary>
        /// <param name="orderId">订单编号</param>
        /// <param name="promotionId">优惠ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="errorMess">错误描述</param>
        /// <param name="receiveStatus">领取状态</param>
        /// <returns></returns>
        public async Task ModifyUserReceiveDetail(long orderId,long promotionId,long userId,long picmID,string errorMess, PromotionExecuteStatus receiveStatus)
        {
            var filter = Filter.And(
                                Filter.Eq(x=>x.OrderID,orderId),
                                Filter.Eq(x=>x.PromotionID,promotionId),
                                Filter.Eq(x=>x.UserID,userId),
                                Filter.Eq(x=>x.PICMID,picmID)
                );
            var update = Update.Set(x=>x.ErrMess,errorMess)
                               .Set(x=>x.ReceiveStatus, receiveStatus);
            if(receiveStatus== PromotionExecuteStatus.Success)
            {
                update = update.Set(x => x.SendTime, DateTime.Now);
            }
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 批量把用户领取记录领取状态
        /// <summary>
        /// 批量把用户领取记录领取状态
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="receiveStatus">发放状态</param>
        /// <returns></returns>
        public async Task ModifyUserReceiveStatus(long orderId, PromotionExecuteStatus receiveStatus)
        {
            var filter = Filter.Eq(x => x.OrderID, orderId);
            var update = Update.Set(x => x.ReceiveStatus, receiveStatus);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 从排队中改为执行中
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public async Task ModifyReceiveStatusQueryToExecuting(long orderId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderID, orderId),
                                Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Queue)
                                );
            var update = Update.Set(x => x.ReceiveStatus, PromotionExecuteStatus.Executing);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 执行中改为排队中
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public async Task ModifyReceiveStatusExecutingToQuery(long orderId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderID, orderId),
                                Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Executing)
                                );
            var update = Update.Set(x => x.ReceiveStatus, PromotionExecuteStatus.Queue);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 批量把用户领取记录状态改为失败，且原因为领取超时
        /// <summary>
        /// 批量把用户领取记录领取状态
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="receiveStatus">发放状态</param>
        /// <returns></returns>
        public async Task ModifyUserReceiveStatusByOverTime(long orderId, string errMess)
        {
            var filter = Filter.Eq(x => x.OrderID, orderId);
            var update = Update.Set(x => x.ReceiveStatus, PromotionExecuteStatus.Failure)
                               .Set(x => x.ErrMess, errMess);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 领取中的变为领取超时
        public async Task ModifyReceiveStatusByOverTime(long orderId, string errMess)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderID, orderId),
                                Filter.Eq(x => x.ReceiveStatus, PromotionExecuteStatus.Executing)
                );
            var update = Update.Set(x => x.ReceiveStatus, PromotionExecuteStatus.Failure)
                               .Set(x => x.ErrMess, errMess);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion


        #region 修改用户领取详细记录修改判断记录状态

        /// <summary>
        /// 修改用户领取详细记录修改
        /// </summary>
        /// <param name="orderId">订单编号</param>
        /// <param name="promotionId">优惠ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="errorMess">错误描述</param>
        /// <param name="receiveStatus">领取状态</param>
        public async Task<bool> ModifyUserReceiveDetailByStatus(long orderId, long promotionId, long userId, long picmID, string errorMess, PromotionExecuteStatus receiveStatus)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.OrderID, orderId),
                                Filter.Eq(x => x.PromotionID, promotionId),
                                Filter.Eq(x => x.UserID, userId),
                                Filter.Eq(x => x.PICMID, picmID),
                                Filter.Ne(x => x.ReceiveStatus, PromotionExecuteStatus.Success)
                );
            var update = Update.Set(x => x.ErrMess, errorMess)
                               .Set(x => x.ReceiveStatus, receiveStatus);
            if (receiveStatus == PromotionExecuteStatus.Success)
            {
                update = update.Set(x => x.SendTime, DateTime.Now);
            }

            var findEn= await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }
        #endregion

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
            int receiveStatus, DateTime? receiveStartTime, DateTime? receiveEndTime,int pageIndex=1,int pageSize=10)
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
