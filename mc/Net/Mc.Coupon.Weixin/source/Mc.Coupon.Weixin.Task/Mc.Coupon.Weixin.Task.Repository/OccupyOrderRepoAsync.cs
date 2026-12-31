using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Repository
{
    public class OccupyOrderRepoAsync : WxCouponBaseRepository_MongoAsync<OccupyOrder, long>
    {
        /// <summary>
        /// 获取待处理的数据总数
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetNoneCount()
        {
            //初始化的订单
            var filter = Filter.Eq(x => x.OccupyStatus, OccupyStatus.None);
            //有商场的订单
            filter = filter & Filter.Gt(x => x.MallID, 0);
            //排除分组订单（分组订单是后台绑定商场时处理的）
            filter = filter & Filter.Where(x => string.IsNullOrEmpty(x.OrderGroupNo));
            return await CountAsync(filter);
        }
        /// <summary>
        /// 获取待处理的所有数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<OccupyOrder>> GetNoneList()
        {
            //初始化的订单
            var filter = Filter.Eq(x => x.OccupyStatus, OccupyStatus.None);
            //有商场的订单
            filter = filter & Filter.Gt(x => x.MallID, 0);
            //排除分组订单（分组订单是后台绑定商场时处理的）
            filter = filter & Filter.Where(x => string.IsNullOrEmpty(x.OrderGroupNo));
            var sort = Sort.Ascending(x => x.Rule_Id).Ascending(x => x.OccupyType);
            return await GetListAsync(filter: filter, sort: sort);
        }

        /// <summary>
        /// 获需要重新处理的失败订单总数
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetFaildCount()
        {
            //状态为失败的订单
            var filter = Filter.Eq(x => x.OccupyStatus, OccupyStatus.Failed);
            //距离上次失败时间超过12小时
            filter = filter & Filter.Lte(x => x.UpdateTime, DateTime.Now.AddHours(-12));
            return await CountAsync(filter);
        }
        /// <summary>
        /// 获取需要重新处理的所有数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<OccupyOrder>> GetFaildList()
        {
            //状态为失败的订单
            var filter = Filter.Eq(x => x.OccupyStatus, OccupyStatus.Failed);
            //距离上次失败时间超过12小时
            filter = filter & Filter.Lte(x => x.UpdateTime, DateTime.Now.AddHours(-12));
            var sort = Sort.Ascending(x => x.Rule_Id).Ascending(x => x.OccupyType);
            return await GetListAsync(filter: filter, sort: sort);
        }
        /// <summary>
        /// 成功更新状态
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SuccessOne(OccupyOrder o)
        {
            o.OccupyStatus = OccupyStatus.Success;
            o.UpdateTime = DateTime.Now;
            o.Updator = "Task";
            o.UpdatorID = 0;
            await UpdateOneAsync(Filter.Eq(x => x.ID, o.ID), o);
        }

        /// <summary>
        /// 预占用成功更新状态
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task PreSuccessOne(OccupyOrder o)
        {
            o.OccupyStatus = OccupyStatus.PreSuccess;
            o.UpdateTime = DateTime.Now;
            o.Updator = "Task";
            o.UpdatorID = 0;
            await UpdateOneAsync(Filter.Eq(x => x.ID, o.ID), o);
        }

        /// <summary>
        /// 失败更新状态
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task FailedOne(OccupyOrder o)
        {
            o.OccupyStatus = OccupyStatus.Failed;
            o.UpdateTime = DateTime.Now;
            o.Updator = "Task";
            o.UpdatorID = 0;
            await UpdateOneAsync(Filter.Eq(x => x.ID, o.ID), o);
        }

        /// <summary>
        /// 查出批次的所有占用单（不管失败成功，有单子就查）
        /// </summary>
        /// <param name="ruleNo"></param>
        /// <returns></returns>
        public async Task<List<OccupyOrder>> GetOccupyOrder(string ruleNo)
        {
            var filter = Filter.Where(x => x.RuleNo == ruleNo);
            return await GetListAsync(filter);
        }
    }
}
