using ShoppingMall.Repository;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.CMS.Repository.MongoDB.DouYin;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 商品刷数据
    /// </summary>
    public class TradeRebateFlushBusiness
    {
        #region GetInstance
        private static Lazy<TradeRebateFlushBusiness> _lazy = new Lazy<TradeRebateFlushBusiness>(() => { return new TradeRebateFlushBusiness(); });
        public static TradeRebateFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private TradeRebateFlushBusiness() { }
        #endregion


    
        private TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        private TradeRebateThawTaskRepository tradeRebateThawTaskRep=> RepositoryContainer.Resolve<TradeRebateThawTaskRepository>();

        private JDHKCreateDeliveryTaskRepository jDHKCreateDeliveryTaskRep=> RepositoryContainer.Resolve<JDHKCreateDeliveryTaskRepository>();

        private TTVerifyStatusSyncTaskRepository tTVerifyStatusSyncTaskRep=> RepositoryContainer.Resolve<TTVerifyStatusSyncTaskRepository>();
        /// <summary>
        /// 每次最多获取的数据条数
        /// </summary>
        private const int PAGE_SIZE = 500;

        /// <summary>
        /// 刷数据
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("开始刷数据流程， 请静候佳音");
            Console.WriteLine("----------------------------------------");

            try
            {
                var tradelist = tradeRebateRep.GetList();

                var tradeRebateNoList = tradelist.Select(x => x.TradeRebateNo).ToList();
                var orders=new List<Order>();

                using (UnitOfWork context = new UnitOfWork())
                {
                    orders = context.OrderRep.GetList(x => tradeRebateNoList.Contains(x.TradeRebateNo)).ToList();
                }

                foreach (var tradeRebate in tradelist)
                {
                    long orderTradeID = 0;
                    if (tradeRebate.TradeRebateType == TradeRebateType.Shop)
                    {
                        var order = orders.FirstOrDefault(x => x.TradeRebateNo == tradeRebate.TradeRebateNo);
                        orderTradeID = order.OrderTradeID;
                    }
                    else {
                       //因为目前线上没有京东速配运费的合单支付单，所以不用处理
                    }

                    tradeRebateRep.UpdateOne(x => x.ID == tradeRebate.ID, u => u.Set(x => x.OrderTradeID, orderTradeID));
                }


                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }

        /// <summary>
        /// 券订单未解冻 数据修复
        /// </summary>
        public void CouponOrderFlush() {
            DateTime startTime = Convert.ToDateTime("2022-06-29 22:30");
            List<Order> orders = new List<Order>();
            using (UnitOfWork work=new UnitOfWork())
            {
                orders = work.OrderRep.GetList(x=>x.DeliverType==DeliverType.Coupon&&!string.IsNullOrEmpty(x.TradeRebateNo) 
                && x.CreateTime>=startTime && x.OrderStatus!=OrderStatus.SystemClose).ToList();
            }
            var orderIds = orders.Select(x => x.ID).ToList();
            var filter = OrderExpandRepository.Filter.Where(x => orderIds.Contains(x.OrderID));
            var project = OrderExpandRepository.Projection.Include(x => x.OrderID).Include(x => x.ThawType);
            var orderExpands= orderExpandRep.GetList(filter: filter,projection:project);
            foreach (var order in orders)
            {
                var orderExpand = orderExpands.FirstOrDefault(x => x.OrderID == order.ID);
                if ((orderExpand?.ThawType ?? 0) == 0) {
                    var task = new TradeRebateThawTask();
                    task.OrderTradeID = order.OrderTradeID;
                    task.TradeRebateNo = order.TradeRebateNo;
                    tradeRebateThawTaskRep.Insert(task);
                }
            }

        }


        /// <summary>
        /// 更新海库发货单执行时间
        /// </summary>
        /// <param name="orderId"></param>
        public void UpdateJDHKCreateDeliveryTask(long orderId)
        {
            jDHKCreateDeliveryTaskRep.UpdateOne(x => x.OrderID == orderId, x => x.Set(t => t.ExecuteTime, DateTime.Now.AddSeconds(30)));

        }

        public void UpdateTTTaskStatus() {
            tTVerifyStatusSyncTaskRep.UpdateMany(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.Executing,x=>x.Set(t=>t.ExecuteStatus,Enum.Custom.ExecuteStatusEnum.WaitExecute).Set(t=>t.ExecuteCount,0));
        }
    }
}
