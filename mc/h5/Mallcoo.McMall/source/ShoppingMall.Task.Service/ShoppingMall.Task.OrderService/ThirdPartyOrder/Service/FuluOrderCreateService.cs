using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Request;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Service;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Response;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThirdPartyOrder.Service
{
    /// <summary>
    /// 福禄订单创建
    /// </summary>
    public class FuluOrderCreateService : ThirdOrderCreateAbstract
    {
        #region GetInstance
        private static Lazy<FuluOrderCreateService> _instance = new Lazy<FuluOrderCreateService>(() => new FuluOrderCreateService());
        public static FuluOrderCreateService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 福禄账号配置
        /// </summary>
        private FuluAccountConfigRepository fuluAccountConfigRepo => RepositoryContainer.Resolve<FuluAccountConfigRepository>();

        /// <summary>
        /// 订单拓展表
        /// </summary>
        private OrderExpandRepository orderExpandRepo => RepositoryContainer.Resolve<OrderExpandRepository>();
        #endregion

        /// <summary>
        /// 商品充值
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override async Task<JobResponse<string>> CreateOrder(ThirdPartyOrderBuyTask task)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                Order order = work.OrderRep.Get(x => x.ID == task.OrderID);
                if (order == null)
                {
                    CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Failed, "未查询到指定订单信息");
                    return JobResponse<string>.Bad("未查询到指定订单信息");
                }
                var accountConfig = fuluAccountConfigRepo.GetByMallId(order.MallID);
                if (accountConfig == null)
                {
                    CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Failed, "福禄账号未配置");
                    return JobResponse<string>.Bad("福禄账号未配置");
                }
                //福禄当前一笔订单仅有一个商品
                OrderDetail orderDetail = work.OrderDetailRep.Get(x => x.OrderID == order.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OrderMode == OrderMode.Order);
                var orderExpand = orderExpandRepo.GetByOrderID(order.ID) ?? new OrderExpand();

                //获取要占用的清结算中心的资金
                decimal sumAmount = GetSettlementAmount(order, orderDetail);
                //清结算中心资金预占用
                ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse> preResponse = await CallSettlementPre(order, sumAmount, accountConfig.AppID);
                if (preResponse.Code != (int)Code.CodeEnum.Success)
                {
                    CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Failed, "清结算中心资金占用失败：" + preResponse.Msg);
                    return JobResponse<string>.Bad("清结算中心资金占用失败：" + preResponse.Msg);
                }


                long.TryParse(orderDetail.ProductSpecCode, out long productId);
                //卡密
                if (orderExpand?.Recharge?.OrderType == 1)
                {
                    var res = await FuluCardOrderSubmitService.GetInstance.Execute(new FuluCardOrderSubmitRequest
                    {
                        buyNum = orderDetail.Quantity,
                        outOrderNo = order.OrderNo,
                        productId = productId
                    }, accountConfig, order.MallID, order.OrderNo);
                    if (!res.IsSuccess())
                    {
                        if (task.ExcuteCount >= 2 && res.code != 504)
                        {
                            //自动退款 考虑风险问题暂不自动退款，待后期优化成手动退
                            //AutoRefund(orderDetail);
                        }
                        CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Failed, "充值失败：" + res.msg);
                        return JobResponse<string>.Bad("充值失败：" + res.msg);
                    }
                    CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_Recharging, task, OrderBuyTaskStatus.Completed, "充值中");//全部创建成功后，设置任务完成
                    orderExpand.Recharge.ThirdOrderNo = res.data.orderNo;
                    orderExpand.Recharge.OperatorSerialNumber = res.data.operatorSerialNumber ?? "";
                    orderExpandRepo.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.Recharge, orderExpand.Recharge));
                    return JobResponse<string>.Ok("充值中");
                }
                //直充
                else
                {
                    var rechargeList = orderExpand.Recharge?.RechargeList ?? new List<ProductRechargeItem>();
                    //全部转成小写方便匹配
                    rechargeList.ForEach(x => { x.Code = x.Code.ToLower(); });
                    var res = await FuluDirectOrderSubmitService.GetInstance.Execute(new FuluDirectOrderSubmitRequest
                    {
                        buyNum = orderDetail.Quantity,
                        outOrderNo = order.OrderNo,
                        productId = productId,
                        chargeAccount = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "chargeaccount")?.Value ?? "",
                        chargeContacts = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "chargecontacts")?.Value ?? "",
                        chargeGameName = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "chargegamename")?.Value ?? "",
                        chargeGameRegion = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "chargegameregion")?.Value ?? "",
                        chargeGameRole = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "chargegamerole")?.Value ?? "",
                        chargeGameSrv = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "chargegamesrv")?.Value ?? "",
                        chargeIp = "",
                        chargePassword = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "chargepassword")?.Value ?? "",
                        chargePwd = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "chargepwd")?.Value ?? "",
                        chargeType = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "chargetype")?.Value ?? "",
                        contactQQ = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "contactqq")?.Value ?? "",
                        contactTel = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "contacttel")?.Value ?? "",
                        contactType = orderExpand.Recharge?.RechargeList.FirstOrDefault(x => x.Code == "contacttype")?.Value ?? "",

                    }, accountConfig, order.MallID, order.OrderNo);
                    if (!res.IsSuccess())
                    {
                        CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_RechargFail, task, OrderBuyTaskStatus.Failed, "充值失败：" + res.msg);
                        //自动退款 考虑风险问题暂不自动退款，待后期优化成手动退
                        //AutoRefund(orderDetail);
                        return JobResponse<string>.Bad("充值失败：" + res.msg);
                    }
                    CompleteTask(work, order, ThirdPartyOrderStatus.Fulu_Recharging, task, OrderBuyTaskStatus.Completed, "充值中");//全部创建成功后，设置任务完成
                    orderExpand.Recharge.ThirdOrderNo = res.data.orderNo;
                    orderExpand.Recharge.OperatorSerialNumber = res.data.operatorSerialNumber ?? "";
                    orderExpandRepo.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.Recharge, orderExpand.Recharge));
                    return JobResponse<string>.Ok("充值中");
                }
            }
        }


        /// <summary>
        /// 调用清结算中心资金预占用接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="sumAmount"></param>
        /// <returns></returns>
        private async Task<ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse>> CallSettlementPre(Order order, decimal sumAmount, string appKey)
        {
            MallSettlementPreRequest preRequest = new MallSettlementPreRequest()
            {
                MallID = order.MallID,
                CashPlatformID = SettlementConfig.CashPlatformID,
                CashBusinessID = SettlementConfig.CashBusinessID_Fulu,
                Ispno = appKey,
                RefID = order.OrderNo,
                PreType = PreType.Use,
                Amount = sumAmount * 100,
                OptionTime = DateTime.Now,
                CreatorID = order.UID,
                Creator = order.UserName
            };
            ThirdParty.Service.Impl.ResponseModel<MallSettlementPreResponse> preResponse = await MallSettlementPreService.GetInstance.Execute(preRequest, order.MallID, order.OrderNo);
            return preResponse;
        }

        /// <summary>
        /// 获取要占用的清结算中心的资金
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private decimal GetSettlementAmount(Order order, OrderDetail orderDetail)
        {
            //获取总的要消耗的预算
            decimal sumAmount = 0;

            sumAmount += orderDetail.CostPrice.Value * (decimal)(orderDetail.Quantity - orderDetail.BackQuantity);

            return sumAmount;
        }
    }
}
