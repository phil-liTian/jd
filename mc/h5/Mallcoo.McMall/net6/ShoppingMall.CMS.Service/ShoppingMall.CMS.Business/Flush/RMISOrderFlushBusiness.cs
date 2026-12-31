using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Return;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 昂捷订单更新程序
    /// </summary>
    public class RMISOrderFlushBusiness
    {
        #region GetInstance
        private static Lazy<RMISOrderFlushBusiness> _lazy = new Lazy<RMISOrderFlushBusiness>(() => { return new RMISOrderFlushBusiness(); });
        public static RMISOrderFlushBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private RMISOrderFlushBusiness() { }
        #endregion

        /// <summary>
        /// 物流
        /// </summary>
        ExpressRepository expressRep
        {
            get { return RepositoryContainer.Resolve<ExpressRepository>(); }
        }


        /// <summary>
        /// 物流公司
        /// </summary>
        ExpressCompanyRepository expressCompanyRep
        {
            get { return RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        }

        ThirdPartyOrderBuyTaskRepository thirdPartyOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        /// <summary>
        /// 订单 发货 smo13465A41195810531064 
        /// </summary>
        public void OrderSendFlush(long orderId, string expressNo)
        {
            //long orderId = 2403468;
            //string expressNo = "SF6026216625213";
            List<long> joinedExpressIDs = new List<long>();
            var service = new ExpressService();
            try
            {
                var historyBusiness = new OrderHistoryBusiness();
                CMSUserSModel user = new CMSUserSModel
                {
                    ID = 0,
                    Name = "系统"
                };
                historyBusiness.AddOld(orderId, user);
                //修改订单
                using (var work = new OrderUnitOfWork())
                {
                    var order = work.OrderRep.Get(orderId);


                    #region 物流公司+物流单号 重复性判断

                    var ExpressList = expressRep.GetList(x => x.OrderID == orderId && x.SourceType == Enum.Express.SourceType.Shopping);

                    List<long> CompanyIDs = new List<long> { 23 };
                    var ExpressCompanyList = expressCompanyRep.GetList(x => CompanyIDs.Contains(x.ID)).ToList();

                    foreach (var cId in CompanyIDs)
                    {
                        var company = ExpressCompanyList.Where(ec => ec.ID == cId).FirstOrDefault();

                        var exsitExpress = ExpressList.Where(x => x.ExpressNumber == expressNo && x.CompanyCode == company.CompanyCode).FirstOrDefault();

                        if (exsitExpress != null)
                        {
                            throw new Exception("存在相当物流公司的相同物流单号");
                        }


                    }

                    #endregion

                    Express express = new Express();
                    foreach (var cid in CompanyIDs)
                    {
                        var company = ExpressCompanyList.Where(ec => ec.ID == cid).FirstOrDefault();

                        express = service.AddExpress(order, company, expressNo, user.ID, user.Name);
                        express.Updator = user.Name;
                        express.UpdatorID = user.ID;
                        joinedExpressIDs.Add(express.ID);
                        ShoppingMall.General.Helper.SubscribeKuaidi100(express);
                        service.Success(express);
                    }

                    order.OrderStatus = OrderStatus.Send;
                    order.LogisticsStatus = LogisticsStatus.Sent;
                    order.ShipTime = DateTime.Now;
                    order.UpdateTime = DateTime.Now;
                    order.Updator = user.Name;
                    order.UpdatorID = user.ID;
                    //默认将最后一条记录记录到订单中,当且仅当订单未记录过物流信息
                    if (express != null && order.ExpressNumber != express.ExpressNumber)
                    {
                        order.ExpressComCode = express.CompanyCode;
                        order.ExpressComName = express.CompanyName;
                        order.ExpressNumber = express.ExpressNumber;
                    }

                    work.OrderRep.Update(order);
                    work.Save();


                    historyBusiness.AddOneOrderHistory(order.ID, order.UID, order.UserName, "猫酷订单后台发货", OrderOperateType.Order_Send);
                }
                historyBusiness.AddNew();

            }
            catch (Exception ex)
            {
                Console.WriteLine("订单发货失败");
            }
        }

        /// <summary>
        /// 退单 驳回 smo13465B31195810539895 
        /// </summary>
        /// <param name="returnOrderId"></param>
        public void ReturnOrderReject(long returnOrderId)
        {

            //returnOrderId = 2033466;

            using (UnitOfWork work = new UnitOfWork())
            {
                var returnOrder = work.ReturnOrderRep.Get(x => x.ID == returnOrderId);
                returnOrder.ReturnOrderStatus = ReturnOrderStatus.Request;
                work.ReturnOrderRep.Update(returnOrder);
                work.Save();
            }
            Console.WriteLine("退单已置成申请状态");
            ReturnOrderBusiness.GetInstance.Reject(returnOrderId, 0, "系统驳回", new CMSUserSModel
            {
                ID = 0,
                Name = "系统"
            });
            Console.WriteLine("退单已置成驳回状态");
        }

        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="mallId"></param>
        public void UpdThirdOrderTask(long mallId)
        {
            thirdPartyOrderBuyTaskRep.UpdateMany(x => x.MallID == mallId && x.OrderBuyTaskStatus == OrderBuyTaskStatus.Processing, x => x.Set(t => t.OrderBuyTaskStatus, OrderBuyTaskStatus.Created));
        }


        /// <summary>
        /// 订单出库
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public string RMIS_SalesOrderOut(string orderNo)
        {

            using (UnitOfWork work = new UnitOfWork())
            {
                Order order = work.OrderRep.Get(x => x.OrderNo == orderNo);
                if (order == null) {
                    return "未查询到订单信息";
                }

                if (order.ProductSource3TP != ProductSource3TP.RMIS)
                {
                    return "非昂捷订单";
                }
                RMIS_INOUT_STORERequest request = new RMIS_INOUT_STORERequest()
                {
                    sid = RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo)
                };
                var response = RMIS_OrderService.GetInstance.InvokeRMISAPI<object>(order.MallID, request, RMISApiUrl.PRODUCT_STORE_ENTRY_OR_OUT);
                if (!response.IsSuccess)
                {
                    return $"订单出库失败:{response.Message}";
                }
                return "出库成功";
            }
        }
    }
}
