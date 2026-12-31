using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using Mc.Tuan.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 领取记录任务表
    /// </summary>
    public class PromotionUserReceiveOrderRepo : MallSPBaseRepository_Mongo<PromotionUserReceiveOrder, long>
    {
        public async Task<List<PromotionUserReceiveOrder>> GetPromotionUserReceiveOrderList()
        {
            var filter = Filter.Eq(x => x.ExecuteStatus, Mall.Enum.PromotionExecuteStatus.Queue);
            var sort = Sort.Ascending(x => x.ID);
            return await base.GetListAsync(filter: filter, sort: sort, limit: 20);
        }

        public async Task ModifyManyAsync(List<long> orderIDList)
        {
            var filter = Filter.In(x => x.ID, orderIDList);
            var update = Update.Set(x => x.ExecuteStatus, PromotionExecuteStatus.Executing);
            await base.UpdateManyAsync(filter: filter, update: update);
        }

        #region  查询需要写入HangFire的数据
        /// <summary>
        /// 查询需要写入HangFire的数据（100条）
        /// </summary>
        /// <returns></returns>
        public async Task<List<PromotionUserReceiveOrder>> GetWriteHangFireOrderList()
        {
            var filter =Filter.And(
                                   Filter.Eq(x => x.IsWriteToHangFire,0),
                                   Filter.Eq(x => x.ExecuteStatus, PromotionExecuteStatus.Queue)
                                   );
           
            var sort = Sort.Ascending(x => x.ID);
            return await base.GetListAsync(filter: filter, sort: sort, limit: 100,readPreference:ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 把查询出来的数据改为已写入hangfire
        /// </summary>
        /// <param name="orderIDList"></param>
        /// <returns></returns>
        public async Task ModifyWriteHangfireStatusManyAsync(List<long> orderIDList)
        {
            var filter = Filter.In(x => x.ID, orderIDList);
            var update = Update.Set(x => x.IsWriteToHangFire, 1);
            await base.UpdateManyAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 把写入Hangfire失败的数据重置到初始状态
        /// </summary>
        /// <param name="orderIDList"></param>
        /// <returns></returns>
        public async Task ResetModifyWriteHangfireStatusManyAsync(List<long> orderIDList)
        {
            var filter = Filter.In(x => x.ID, orderIDList);
            var update = Update.Set(x => x.IsWriteToHangFire, 0);
            await base.UpdateManyAsync(filter: filter, update: update);
        }


        /// <summary>
        /// 回调时查询修改数据
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<PromotionUserReceiveOrder> ChangeExecuteStatusById(long orderId)
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.ID, orderId),
                         Filter.Eq(x => x.ExecuteStatus, PromotionExecuteStatus.Queue),
                         Filter.Eq(x => x.IsWriteToHangFire, 1)
                );
            var update = Update.Set(x=>x.ExecuteStatus, PromotionExecuteStatus.Executing);

            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 查询需要发券的记录
        /// <summary>
        /// 查询需要发券的记录
        /// </summary>
        /// <returns></returns>
        public async Task<PromotionUserReceiveOrder> GetReceiveOrder()
        {
            var filter = Filter.Eq(x => x.ExecuteStatus, Mall.Enum.PromotionExecuteStatus.Queue);
            var sort = Sort.Ascending(x => x.ID);
            //var findTaskOrderEn = await base.GetAsync(filter: filter);
            //if (findTaskOrderEn != null)
            //{
            //    var update = Update.Set(x => x.ExecuteStatus, Mall.Enum.PromotionExecuteStatus.Executing)
            //                       .Set(x => x.ExecuteTime, DateTime.Now);
            //    return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: sort);
            //}
            //else
            //{
            //    return null;
            //}
            var update = Update.Set(x => x.ExecuteStatus, Mall.Enum.PromotionExecuteStatus.Executing)
                                  .Set(x => x.ExecuteTime, DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: sort);
        }

        #endregion

        #region 把发券中的记录改为等待中重试发券
        /// <summary>
        /// 把发券中的记录改为等待中重试发券
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <returns></returns>
        public async Task<PromotionUserReceiveOrder> ResetSendCoupon(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.IsWriteToHangFire, 1),
                                Filter.Eq(x=>x.ExecuteStatus, Mall.Enum.PromotionExecuteStatus.Executing),
                                Filter.Gt(x=>x.RetryOverCount,0)
                );
            var update = Update.Set(x => x.ExecuteStatus, Mall.Enum.PromotionExecuteStatus.Queue)
                               .Set(x => x.IsWriteToHangFire,0)
                               .Inc(x => x.RetryOverCount, -1);
           return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 任务执行完成
        /// <summary>
        /// 任务执行完成
        /// </summary>
        /// <param name="id">订单</param>
        /// <param name="executeStatus">执行结果</param>
        /// <returns></returns>
        public async Task ExecuteComplate(long id, PromotionExecuteStatus executeStatus)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.ExecuteStatus, executeStatus);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion


        #region 查询一段时间还没处理完的任务

        public async Task<Tuple<PromotionUserReceiveOrder,bool>> GetResetReceiveOrder()
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.ExecuteStatus, Mall.Enum.PromotionExecuteStatus.Executing), 
                         // 任务执行10分钟了还没结束 视为异常数据
                         Filter.Lt(x => x.ExecuteTime, DateTime.Now.AddMinutes(-10))
                        );
            var findTaskOrderEn = await base.GetAsync(filter: filter);
            if(findTaskOrderEn!=null)
            {
                filter = Filter.And(filter,
                         Filter.Gt(x => x.RetryOverCount, 0)
                         );
                var update = Update.Set(x => x.ExecuteStatus, PromotionExecuteStatus.Queue)
                                   .Inc(x => x.RetryOverCount,-1);
                var sort = Sort.Ascending(x => x.ID);
                var findEn= await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: sort);
                if(findEn!=null)
                {
                    // 能找到且更改成功了
                    return new Tuple<PromotionUserReceiveOrder, bool>(findEn, true);
                }
                else
                {
                    // 能找到  但是更改失败了 
                    return new Tuple<PromotionUserReceiveOrder, bool>(findTaskOrderEn, false);
                }
            }

            return new Tuple<PromotionUserReceiveOrder, bool>(null,false);
        }

        #endregion

    }
}
