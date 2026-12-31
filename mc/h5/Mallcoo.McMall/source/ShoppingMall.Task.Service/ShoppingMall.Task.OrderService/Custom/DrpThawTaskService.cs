using Mc.HF.ContractModels;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 分销解冻任务
    /// </summary>
    public class DrpThawTaskService
    {
        #region GetInstance
        private static Lazy<DrpThawTaskService> _instance = new Lazy<DrpThawTaskService>(() => new DrpThawTaskService());
        public static DrpThawTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private static DrpThawTaskRepository drpThawTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpThawTaskRepository>();

        private static DrpSubAccountRepository drpSubAccountRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpSubAccountRepository>();

        private static CustomOrderRepository customOrderRep=> MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderRepository>();
        private static AutoIncrementedRepository autoIncrementedRep
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<AutoIncrementedRepository>(); }
        }



        /// <summary>
        /// 订单接口任务
        /// </summary>
        /// <returns></returns>
        public JobResponse DrpThawJob()
        {
            var result = new JobResponse();
            DrpThawTask task = drpThawTaskRep.GetOne();
            if (task == null)
            {
                return result;
            }
            var drpSubAccount = drpSubAccountRep.Get(x => x.OrderTradeID == task.OrderTradeID && x.ShopID == task.ShopID);
            if (!drpSubAccount.IsShare)
            {
                drpThawTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "分账未成功");
                result.Message = "分账未成功";
                result.Code = -1;
                return result;
            }
            if (drpSubAccount.IsThaw)
            {
                drpThawTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "已解冻");
                result.Message = "已解冻";
                result.Code = 1;
                return result;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var orderTrade = work.OrderTradeRep.Get(x => x.ID == task.OrderTradeID);
                string sharingOrderNo = autoIncrementedRep.GetDrpShareNo(task.MallID); // 完结分账单号，业务完结分账单号，注意唯一
                SharingFinishOrderRequest request = new SharingFinishOrderRequest()
                {
                    MallId = task.MallID,
                    ShopId = task.ShopID,
                    MchId = 0,
                    SharingOrderNo = sharingOrderNo,
                    OrderNo = task.TradeRebateNo,
                    Description = "电商解冻",
                    PayTarget = 8 //电商
                };
                PayResponse<SharingFinishOrderResult> response = null;
                string requestStr = "";
                string responseStr = "";
                var customOrder= customOrderRep.Get(x => x.OrderTradeID == drpSubAccount.OrderTradeID);
                //如果是批量下单 则调整应用类型
                DrpSubAccount bcDrpSubAccount = null;
                if (customOrder != null && customOrder.BCOrderID > 0) {
                    request.PayTarget = 35;//批量下单
                    using (EFContext context=new EFContext())
                    {
                        var bcOrder= context.BatchCustomOrder.FirstOrDefault(x => x.ID == customOrder.BCOrderID);
                        bcDrpSubAccount = drpSubAccountRep.Get(x => x.OrderTradeID == bcOrder.OrderTradeID, readPreference: ReadPreference.PrimaryPreferred);
                        if (bcDrpSubAccount.IsThaw)
                        {
                            drpThawTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "已解冻");
                            result.Message = "已解冻";
                            result.Code = 1;
                            return result;
                        }
                    }
                   
                }
                if (orderTrade.PayType != Mallcoo.Lib.Enum.PayType.OfflineRemit)
                {
                    response = Mc.PayCenter.Client.PayService.Instance.SharingFinishOrder(request);
                    requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(request);
                    responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(response);
                    if (response.Code != 1)
                    {
                        drpThawTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, $"解冻接口失败:{response.Message}", DateTime.Now.AddHours(1), request: requestStr, response: requestStr);
                        return result;
                    }
                }

                //更新 drpSubAccount 
                drpSubAccountRep.UpdateOne(x => x.ID == drpSubAccount.ID && !x.IsThaw, x => x.Set(t => t.IsThaw, true).Set(t => t.PayFinishSharingOrderId, response?.Data?.PayFinishSharingOrderId ?? ""));

                if (bcDrpSubAccount != null) {
                    drpSubAccountRep.UpdateOne(x => x.ID == bcDrpSubAccount.ID && !x.IsThaw, x => x.Set(t => t.IsThaw, true).Set(t => t.PayFinishSharingOrderId, response?.Data?.PayFinishSharingOrderId ?? ""));
                }
                var drpOrders = work.DrpOrderRep.GetList(x => x.TradeID == drpSubAccount.OrderTradeID).ToList();
                work.DrpOrderRep.UpdateTrawStatus(work, drpSubAccount.OrderTradeID, DrpOrderStatus.Traw);
                foreach (var drpOrder in drpOrders)
                {
                    //分销订单变更记录
                    DrpActivity drpActivity = new DrpActivity(0, drpOrder.ID, (int)drpOrder.OrderStatus, (int)DrpOrderStatus.Traw, drpSubAccount.SelfBuy ? DrpOrderActionType.DrpThaw : DrpOrderActionType.DrpThaw);

                    work.DrpActivityRep.Insert(drpActivity);
                }
                work.Save();
                drpThawTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "已解冻", DateTime.Now, request: requestStr, response: requestStr);
            }


            return result;
        }
    }
}
