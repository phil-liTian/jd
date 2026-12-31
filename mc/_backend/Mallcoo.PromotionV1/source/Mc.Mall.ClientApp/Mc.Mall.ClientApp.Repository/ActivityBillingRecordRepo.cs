using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 开票记录
    /// </summary>
    public class ActivityBillingRecordRepo : MallSPBaseRepository_Mongo<ActivityBillingRecord, long>
    {
        #region 查询用户开票成功的订单数据
        /// <summary>
        /// 查询用户开票成功的订单数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<List<long>> GetBillingSuccessList(long mallID,long userID)
        {
            var orderIdList = new List<long>();
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.Status, 2),
                                Filter.Eq(x => x.UserID, userID)
                );
            var projection = Projection.Include(x => x.OrderIdList);
            var list= await base.GetListAsync(filter: filter, projection: projection);
            if(list != null && list.Count > 0)
            {
                foreach(var item in list)
                {
                    orderIdList.AddRange(item.OrderIdList);
                }
            }
            return orderIdList;
        }
        #endregion

        #region 查询用户开票中的订单数据
        /// <summary>
        /// 查询用户开票中的订单数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<List<long>> GetBillingExecuteingList(long mallID, long userID)
        {
            var orderIdList = new List<long>();
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.Status, 1),
                                Filter.Eq(x => x.UserID, userID)
                );
            var projection = Projection.Include(x => x.OrderIdList);
            var list = await base.GetListAsync(filter: filter, projection: projection);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    orderIdList.AddRange(item.OrderIdList);
                }
            }
            return orderIdList;
        }
        #endregion

        #region 是否可以开票
        /// <summary>
        /// 是否可以开票
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="orderIdList">订单列表</param>
        /// <returns></returns>
        public async Task<bool> IsCanBilling(long mallID,long userID,List<long> orderIdList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.UserID,userID),
                                Filter.Ne(x => x.Status,3),
                                Filter.AnyIn(x => x.OrderIdList,orderIdList)
                                //,
                                                                            //Filter.ElemMatch(
                                                                            //    x => x.OrderIdList,(new FilterDefinitionBuilder<long>()).In(y => y,orderIdList)
                                                                            //        )
                );
            return await base.ExistsAsync(filter: filter);
        }
        #endregion
    }
}
