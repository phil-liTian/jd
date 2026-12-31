using Mc.Incentive.Entity;
using Mc.Incentive.Task.Repository;
using Mc.Incentive.Task.Service;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.RefreshData.Flush
{
    /// <summary>
    /// 订单子表MallID补全
    /// </summary>
    internal class OrderItemMallIDFlush
    {
        #region Init
        private static Lazy<OrderItemMallIDFlush> lazy = new Lazy<OrderItemMallIDFlush>(() => { return new OrderItemMallIDFlush(); });
        public static OrderItemMallIDFlush GetInstance => lazy.Value;
        private OrderItemMallIDFlush() { }
        #endregion

        #region 仓储
        /// <summary>
        /// 订单表仓储
        /// </summary>
        private IncentiveOrderRepositoryAsync incentiveOrderRepAsync => RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>();

        /// <summary>
        /// 订单明细表仓储
        /// </summary>
        private IncentiveOrderItemRepositoryAsync incentiveOrderItemRepAsync => RepositoryContainer.Resolve<IncentiveOrderItemRepositoryAsync>();
        #endregion

        /// <summary>
        /// 每页获取数据条数
        /// </summary>
        private const int LIMIT = 1000;

        /// <summary>
        /// 最大获取数据页码
        /// </summary>
        private const int MAX_PAGE = 10000;

        /// <summary>
        /// 刷数据
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Flush()
        {
            Loger.GetInstance.LogInfo("开始执行 订单子表MallID补全，本次执行预计耗时 200 秒，请耐心等待");

            var stopwatch = Stopwatch.StartNew();

            int count = await HandleOrderItem();

            stopwatch.Stop();
            Loger.GetInstance.LogInfo($"恭喜，全部完成，本次一共处理 {count} 条数据，共耗时 {stopwatch.Elapsed.TotalSeconds} 秒");

        }

        /// <summary>
        /// 处理订单子项
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task<int> HandleOrderItem()
        {
            int count = 0;

            long maxID = 0;
            for (int i = 0; i < MAX_PAGE; i++)
            {
                Loger.GetInstance.LogInfo($"开始处理第 {i + 1} 页数据");

                List<IncentiveOrderItem> orderItemList = await incentiveOrderItemRepAsync.FlushGetPageByID(maxID, LIMIT);
                if (orderItemList.Count == 0)
                {
                    Loger.GetInstance.LogInfo("本页未获取到数据，执行结束");
                    break;
                }

                maxID = orderItemList.Max(x => x.ID);

                IEnumerable<long> orderIDs = orderItemList.Select(x => x.OrderID).Distinct();
                List<IncentiveOrder> orderList = await incentiveOrderRepAsync.FlushGetListByIDs(orderIDs);
                Dictionary<long, IncentiveOrder> orderDic = orderList.ToDictionary(x => x.ID);

                //处理mallID
                count += await HandleItemMallID(orderItemList, orderDic);
            }

            return count;
        }

        /// <summary>
        /// 处理订单详情的MallID
        /// </summary>
        /// <param name="orderItemList"></param>
        /// <param name="orderDic"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task<int> HandleItemMallID(List<IncentiveOrderItem> orderItemList, Dictionary<long, IncentiveOrder> orderDic)
        {
            int count = 0;
            //循环一条一条处理
            foreach (IncentiveOrderItem orderItem in orderItemList)
            {
                //如果已经有MallID了则无需再次赋值
                if (orderItem.MallID > 0)
                {
                    continue;
                }

                if (!orderDic.ContainsKey(orderItem.OrderID))
                {
                    Loger.GetInstance.LogInfo($"订单详情未找到对应的订单信息：OrderItemID：{orderItem.ID}，OrderID：{orderItem.OrderID} ");
                    continue;
                }

                IncentiveOrder order = orderDic[orderItem.OrderID];
                //MallID补全
                await incentiveOrderItemRepAsync.FlushComplementMallID(orderItem.ID, order.MallID);
                count++;
            }

            return count;
        }
    }
}
