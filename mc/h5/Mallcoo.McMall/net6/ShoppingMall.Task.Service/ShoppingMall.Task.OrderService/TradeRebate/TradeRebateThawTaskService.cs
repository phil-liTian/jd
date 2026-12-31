using Mallcoo.Lib.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Consume.Service.ContractModel;
using Mc.Mall.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Std;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Inventory;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Group;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class TradeRebateThawTaskService
    {
        #region GetInstance
        private static Lazy<TradeRebateThawTaskService> _instance = new Lazy<TradeRebateThawTaskService>(() => new TradeRebateThawTaskService());
        public static TradeRebateThawTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 2;

        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 20;

        #region 仓储
        private static TradeRebateRepository tradeRebateRep
        {
            get
            {
                return RepositoryContainer.Resolve<TradeRebateRepository>();
            }
        }
        private static TradeRebateThawTaskRepository taskRep
        {
            get
            {
                return RepositoryContainer.Resolve<TradeRebateThawTaskRepository>();
            }
        }
        private static AutoIncrementedRepository autoIncrementedRep
        {
            get { return RepositoryContainer.Resolve<AutoIncrementedRepository>(); }
        }

        /// <summary>
        /// 佣金分账任务表 仓储实例
        /// </summary>
        private BrokerageShareTaskRepository brokerageShareTaskRep => RepositoryContainer.Resolve<BrokerageShareTaskRepository>();

        #endregion 

        public void StartThawJob()
        {
            var taskList = taskRep.GetList(filterExp: x => x.Status == Status.Normal && x.ExcuteCount < ExcuteCount, limit: _pageSize);
            if (taskList == null || taskList.Count == 0)
            {
                return;
            }
            var orderTradeIds = taskList.Select(x => x.OrderTradeID).ToList();
            var orderTradeDict=new Dictionary<long, IEnumerable<long>>();
            using (UnitOfWork work=new UnitOfWork())
            {
                var orders= work.OrderRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID)).Select(x => new { x.OrderTradeID, x.ID }).ToList();
                orderTradeDict= orders.GroupBy(x => x.OrderTradeID).ToDictionary(x => x.Key, x => x.Select(t => t.ID));
            }
            foreach (var task in taskList)
            {
                var tradeRebate = tradeRebateRep.Get(x => x.TradeRebateNo == task.TradeRebateNo);

                if (tradeRebate == null)
                {
                    ThawFail(task.ID, "", "数据查询异常");
                    continue;
                }
                if (tradeRebate.TradeRebateType == TradeRebateType.JDVOP)
                {
                    ThawSuccess(task.ID, "", "VOP订单会单独进行解冻(VOP分账任务完成后)");//解冻成功
                    continue;
                }
                if (orderTradeDict.ContainsKey(task.OrderTradeID)) {
                    var orderIds = orderTradeDict[task.OrderTradeID];
                   var existBrokerageShare= brokerageShareTaskRep.Exists(x => orderIds.Contains(x.OrderID),readPreference:ReadPreference.PrimaryPreferred);
                    if (existBrokerageShare) {
                        ThawSuccess(task.ID, "", "存在抽佣订单，等待抽佣完成后解冻");//解冻成功
                        continue;
                    }
                }

                if (tradeRebate.IsThawed == false && tradeRebate.Amount > 0)
                {
                    string sharingOrderNo = autoIncrementedRep.GetSharingOrderNo(tradeRebate.MallID); // 完结分账单号，业务完结分账单号，注意唯一

                    #region 解冻商户维度交易单金额
                    SharingFinishOrderRequest request = new SharingFinishOrderRequest()
                    {
                        MallId = tradeRebate.MallID,
                        ShopId = tradeRebate.TradeRebateType == TradeRebateType.Shop ? tradeRebate.ShopID : 0,
                        MchId = tradeRebate.TradeRebateType == TradeRebateType.Shop ? 0 : Convert.ToInt64(tradeRebate.JDSendPostFeeAccount),
                        SharingOrderNo = sharingOrderNo,
                        OrderNo = task.TradeRebateNo,
                        Description = tradeRebate.TradeRebateType == TradeRebateType.Shop ? "电商解冻" : "电商运费解冻",
                        PayTarget = 8
                    };

                    var response = Mc.PayCenter.Client.PayService.Instance.SharingFinishOrder(request);
                    var requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(request);
                    var responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(response);

                    if (response.Code == (int)CodeEnum.Success)
                    {
                        tradeRebateRep.UpdateOne(x => x.ID == tradeRebate.ID, u => u.Set(x => x.IsThawed, true).Set(x => x.SharingOrderNo, sharingOrderNo));//设置为解冻状态
                        ThawSuccess(task.ID, requestStr, responseStr);//解冻成功
                    }
                    else
                    {
                        ThawFail(task.ID, requestStr, responseStr);//解冻失败
                        continue;
                    }
                    #endregion
                }
                else
                {
                    ThawSuccess(task.ID, "", "已经被其它任务解冻成功，或交易金额为0无需解冻");//解冻成功
                }

                #region 京东速配运费解冻, 目前京东速配运费不支持解冻，因为支付时，默认已解冻
                if (tradeRebate.TradeRebateType == TradeRebateType.Shop && false)
                {
                    CreateJDSendPostThawTask(task.OrderTradeID);
                }
                #endregion
            }
        }

        /// <summary>
        /// 创建京东运费交易单解冻任务
        /// 需要所有OrderTrade下所有的订单都已经解冻成功之后，才能解冻京东速配运费
        /// </summary>
        /// <param name="orderTradeID"></param>
        private void CreateJDSendPostThawTask(long orderTradeID)
        {
            //交易单下所有分账交易数据(包含多商户交易单+京东速配运费单)
            var allTradeRebate = tradeRebateRep.GetList(x => x.OrderTradeID == orderTradeID);
            //未解冻的商户分账交易单
            var unThawShopTradeRebate = allTradeRebate.FirstOrDefault(x => x.TradeRebateType == TradeRebateType.Shop && x.IsThawed == false);
            //未解冻的京东速配运费交易单
            var unThawjdSendPostTradeRebate = allTradeRebate.FirstOrDefault(x => x.TradeRebateType == TradeRebateType.JDSendPostFee && x.IsThawed == false);

            ///如果所有交易单都解冻，且存在未解冻京东速配的交易单，则需要解冻该笔京东速配的交易单
            if (unThawShopTradeRebate == null && unThawjdSendPostTradeRebate != null)
            {
                TradeRebateThawTask thawTask = new TradeRebateThawTask()
                {
                    TradeRebateNo = unThawjdSendPostTradeRebate.TradeRebateNo,
                    OrderTradeID = unThawjdSendPostTradeRebate.OrderTradeID,
                };

                taskRep.Insert(thawTask);
            }
        }

        /// <summary>
        /// 成功处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void ThawSuccess(string id, string request, string response)
        {
            taskRep.UpdateOne(x => x.ID == id, TradeRebateThawTaskRepository.Update.Set(x => x.Request, request).Set(x => x.Response, response).
                Set(x => x.IsProcess, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Status, Status.Deleted).Inc(x => x.ExcuteCount, 1));
        }

        /// <summary>
        /// 失败处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void ThawFail(string id, string request, string response)
        {
            taskRep.UpdateOne(x => x.ID == id, TradeRebateThawTaskRepository.Update.Set(x => x.Request, request).Set(x => x.Response, response).
                Set(x => x.UpdateTime, DateTime.Now).Inc(x => x.ExcuteCount, 1));
        }
    }
}
