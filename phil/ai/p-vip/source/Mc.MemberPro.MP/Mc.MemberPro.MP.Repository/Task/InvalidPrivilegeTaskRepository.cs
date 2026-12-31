using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.MP.Repository
{
    /// <summary>
    /// 会员发放权益作废任务表 仓储
    /// </summary>
    public class InvalidPrivilegeTaskRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<InvalidPrivilegeTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(InvalidPrivilegeTask entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 根据指定退款单，重置其作废任务【重新退款】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="refundNo">退款单ID</param>
        /// <returns></returns>
        public async Task ReInvalidByRefund(long mallID, long orderID, string refundNo)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.OrderID == orderID && x.RefundNo == refundNo);
            var update = Update.Set(x => x.ExecuteStatus, Enum.TaskExecuteStatus.Waiting).Set(x => x.Count, 0)
                .Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Desc, "重新退款");

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取指定退款单对应的任务实体
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="orderID">订单ID</param>
        /// <param name="refundNo">退款单ID</param>
        /// <returns></returns>
        public async Task<InvalidPrivilegeTask> GetByRefund(long mallID, long orderID, string refundNo)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.OrderID == orderID && x.RefundNo == refundNo);

            return await GetAsync(filter);
        }
    }
}
