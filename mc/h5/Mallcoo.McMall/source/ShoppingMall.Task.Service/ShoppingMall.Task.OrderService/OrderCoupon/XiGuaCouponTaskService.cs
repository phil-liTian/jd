using Mall.Entity;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.HF.ContractModels;
using Mc.MessageCenter.Protocol.MessageInfo;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.General.Respository;
using ShoppingMall.Task.OrderService.Config;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.XiGuaCoupon;
using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderCoupon
{

    /// <summary>
    /// 西瓜券发券通知任务
    /// </summary>
    public class XiGuaCouponTaskService
    {
        #region GetInstance
        private static Lazy<XiGuaCouponTaskService> _lazy = new Lazy<XiGuaCouponTaskService>(() => { return new XiGuaCouponTaskService(); });
        public static XiGuaCouponTaskService GetInstance => _lazy.Value;
        private XiGuaCouponTaskService() { }
        #endregion

        #region 仓储

        private XiGuaCouponTaskRepository xiGuaCouponTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<XiGuaCouponTaskRepository>();

        /// <summary>
        /// 券订单明细 仓储
        /// </summary>
        private static CouponOrderDetailRepository CouponOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        private static XGCouponDetailRepository xGCouponDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<XGCouponDetailRepository>();

        private static XiGuaCouponBuyTaskRepository xiGuaCouponBuyTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<XiGuaCouponBuyTaskRepository>();

        private static XGCouponPutInRepository xGCouponPutInRep => MongoDB.Repository.RepositoryContainer.Resolve<XGCouponPutInRepository>();

        #endregion

        /// <summary>
        /// 发券通知任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> Job(int type)
        {
            var tasks = xiGuaCouponTaskRep.GetList(type, 10, 5);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var orderIds = tasks.Select(x => x.OrderID).Distinct().ToList();
            var orderDetailIds = tasks.Select(x => x.OrderDetailID).ToList();
            var couponOrderDetails = CouponOrderDetailRep.GetByOrderDetailIds(orderDetailIds);
            List<Order> orderList = new List<Order>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orderList = work.OrderRep.GetListByIds(orderIds);
            }
            var mallIds = tasks.Select(x => x.MallID).Distinct().ToList();
            var configs = XGCouponConfigService.GetInstance.GetConfigByMallIds(mallIds);
            Dictionary<long, XiGuaCouponConfig> dictConfig = new Dictionary<long, XiGuaCouponConfig>();
            if (configs.Count > 0)
            {
                dictConfig = configs.ToDictionary(x => x.MallID);
            }
            foreach (XiGuaCouponTask task in tasks)
            {
                var couponOrderDetail = couponOrderDetails.FirstOrDefault(x => x.OrderDetailID == task.OrderDetailID);
                if (couponOrderDetail == null)
                {
                    xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "未查询到券明细", task.PostRefId);
                    Loger.GetInstance.LogError("【西瓜券】未查询到券明细");
                    continue;
                }
                var order = orderList.FirstOrDefault(x => x.ID == couponOrderDetail.OrderID);
                if (order == null)
                {
                    xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "未查询到订单信息", task.PostRefId);
                    Loger.GetInstance.LogError("【西瓜券】未查询到订单信息");
                    continue;
                }
                if (!dictConfig.ContainsKey(task.MallID))
                {
                    xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "未查询到商场配置", task.PostRefId);
                    Loger.GetInstance.LogError("【西瓜券】未查询到商场配置");
                    continue;
                }
                //获取西瓜券的券码
                string vcode = McCouponUtil.GetThirdVCode(couponOrderDetail.VCode);
                var config = dictConfig[task.MallID];
                var xgCouponDetail = xGCouponDetailRep.Get(x => x.VCode == vcode && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (xgCouponDetail == null)
                {
                    xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "未查询到西瓜券明细信息", task.PostRefId);
                    Loger.GetInstance.LogError("【西瓜券】未查询到西瓜券明细信息");
                    continue;
                }
                task.PostRefId = xgCouponDetail.PutInCode;
                if (type == 2)
                {
                    var request = new ThirdParty.Service.Impl.XGCoupon.Request.CouponCancelRequest
                    {
                        code = vcode,
                        postRefId = task.PostRefId
                    };
                    var res = await XGCouponCancelService.GetInstance.Execute(request, config, couponOrderDetail.VCode);
                    if (!res.isSuccess())
                    {
                        xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "【西瓜券】券作废接口报错" + res.message, task.PostRefId);
                        Loger.GetInstance.LogError("【西瓜券】券作废接口报错" + res.message);
                        continue;
                    }
                }
                else if (type == 1)
                {
                    var request = new ThirdParty.Service.Impl.XGCoupon.Request.CouponSendNotifyRequest
                    {
                        bizNo = order.OrderNo + "_" + couponOrderDetail.VCode,
                        organizationRefId = config.OrganizationRefId,
                        phone = order.Mobile,
                        postRefId = task.PostRefId,
                        voucherCode = vcode
                    };
                    var res = await XGCouponSendNotifyService.GetInstance.Execute(request, config, couponOrderDetail.VCode);
                    if (!res.isSuccess())
                    {
                        xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "【西瓜券】发券通知接口报错" + res.message, task.PostRefId);
                        Loger.GetInstance.LogError("【西瓜券】发券通知接口报错" + res.message);
                        continue;
                    }
                }

                xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "执行成功", task.PostRefId);
            }
            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 券核销
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> Verifty(int type)
        {
            var tasks = xiGuaCouponTaskRep.GetList(type, 10, 5);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var vcodeList = tasks.Select(x => x.XiGuaVCode).ToList();
            var xiGuaCoupons = xiGuaCouponTaskRep.GetList(x => vcodeList.Contains(x.XiGuaVCode) && x.Type == 1);
            var xiGuaCouponList = xGCouponDetailRep.GetList(x => vcodeList.Contains(x.VCode));
            var orderIdList = xiGuaCoupons.Select(x => x.OrderID).ToList();
            var orderDetailIdList = xiGuaCoupons.Select(x => x.OrderDetailID).ToList();
            var couponOrderDetailList = CouponOrderDetailRep.GetList(x => orderDetailIdList.Contains(x.OrderDetailID));
            List<Order> orderList = new List<Order>();
            List<OrderDetail> orderDetails = new List<OrderDetail>();

            using (UnitOfWork work = new UnitOfWork())
            {
                orderList = work.OrderRep.GetList(x => orderIdList.Contains(x.ID)).ToList();
                orderDetails = work.OrderDetailRep.GetList(x => orderDetailIdList.Contains(x.ID) && x.OrderMode == Enum.OrderMode.Order && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            }

            foreach (var task in tasks)
            {
                var xgCoupon = xiGuaCoupons.FirstOrDefault(x => x.XiGuaVCode == task.XiGuaVCode);
                var orderDetail = orderDetails.FirstOrDefault(x => x.ID == xgCoupon.OrderDetailID);
                xiGuaCouponTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.MallID, xgCoupon.MallID)
                .Set(t => t.PostRefId, xgCoupon.PostRefId).Set(t => t.McVCode, xgCoupon.McVCode)
                .Set(t => t.OrderID, xgCoupon.OrderID).Set(t => t.OrderDetailID, xgCoupon.OrderDetailID));
                if (orderDetail == null)
                {
                    xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "【西瓜券-核销】-未查询到订单信息", task.PostRefId);
                    continue;
                }

                if (orderDetail.ProductPrepaidType != Enum.ProductPrepaidType.Coupon || orderDetail.ProductPlatform != Enum.ProductPlatformEnum.XGCoupon)
                {
                    xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "当前不是西瓜券订单", task.PostRefId);
                    continue;
                }

                var xiGuaCoupon = xiGuaCouponList.FirstOrDefault(x => x.VCode == x.VCode);
                if (xiGuaCoupon == null)
                {
                    xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "【西瓜券-核销】-未查询到指定发券明细", task.PostRefId);
                    continue;
                }
                var couponOrderDetail = couponOrderDetailList.FirstOrDefault(x => x.MallID == xgCoupon.MallID && x.OrderDetailID == xgCoupon.OrderDetailID && x.VCode == xgCoupon.McVCode);
                if (couponOrderDetail == null)
                {
                    xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "【西瓜券-核销】-未查询到订单券明细", task.PostRefId);
                    continue;
                }
                CouponOrderDetailRep.UpdateOne(x => x.ID == couponOrderDetail.ID && x.CODetailStatus != Enum.CODetailStatus.Used, x => x.Set(t => t.CODetailStatus, Enum.CODetailStatus.Used));
                var order = orderList.FirstOrDefault(x => x.ID == orderDetail.OrderID);

                //撤销
                if (type == 4)
                {

                    var xgCouponDetail = xGCouponDetailRep.Get(x => x.VCode == xgCoupon.XiGuaVCode);
                    var xgCoupponPutIn = xGCouponPutInRep.Get(x => x.ID == xgCouponDetail.XGPutInID);
                    if (!xgCoupponPutIn.AutoRollBack)
                    {
                        xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "无需回退", task.PostRefId);
                        continue;
                    }
                    var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new CancelVerifiParam
                    {

                        ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                        ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                        ChangePeople = "西瓜券通知",
                        ChangePeopleID = order.UID,
                        CouponInfoList = new List<CouponInfo_CancelVerifiParam> {
                        new CouponInfo_CancelVerifiParam
                        {
                            CancelDesc="西瓜券通知",
                            MallID=xgCoupon.MallID,
                            VCode=xgCoupon.McVCode
                        }
                        }
                    });
                    if ((int)res.Code != 1)
                    {
                        xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "【西瓜券-撤销核销】-撤销核销失败:" + res.Message, task.PostRefId);
                        continue;
                    }
                }
                //核销
                else if (type == 3)
                {
                    var request = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam
                    {
                        MallID = xgCoupon.MallID,
                        MallName = xgCoupon.MallID.ToString(),
                        ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                        ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                        IsAllSuccess = true,
                        OperatorID = order.UID,
                        OperatorName = "西瓜券通知",//核销商场名称
                        UseInfoList = new List<UseCoupon_Input> {
                        new UseCoupon_Input{ VCode=xgCoupon.McVCode}
                    },
                        UseShopID = order.ShopID
                    };
                    var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(request);
                    if ((int)res.Code != 1)
                    {
                        xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "【西瓜券-核销】-核销失败:" + res.Message, task.PostRefId);
                        continue;
                    }
                }

                xiGuaCouponTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "核销成功", task.PostRefId);
            }

            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 团券通知
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<JobResponse<string>> GroupCouponNotify(int type)
        {
            var tasks = xiGuaCouponBuyTaskRep.GetList(type, 10, 3);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var mallIds = tasks.Select(x => x.MallID).Distinct().ToList();
            var configs = XGCouponConfigService.GetInstance.GetConfigByMallIds(mallIds);
            Dictionary<long, XiGuaCouponConfig> dictConfig = new Dictionary<long, XiGuaCouponConfig>();
            if (configs.Count != 0)
            {
                dictConfig = configs.ToDictionary(x => x.MallID);
            }
            var vcodeList = tasks.Select(x => x.XiGuaVCode).ToList();
            var xiGuaCouponList = xGCouponDetailRep.GetList(x => vcodeList.Contains(x.VCode));
            var orderDetailIds = tasks.Select(x => x.OrderDetailID).ToList();
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            List<ReturnOrder> returnOrders = new List<ReturnOrder>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orderDetailList = work.OrderDetailRep.GetList(x => orderDetailIds.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OrderMode == Enum.OrderMode.Order).ToList();
                if (type == 2)
                {
                    returnOrders = work.ReturnOrderRep.GetList(x => orderDetailIds.Contains(x.ReturnOrderDetailID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned).ToList();
                }
            }
            foreach (var task in tasks)
            {
                if (!dictConfig.ContainsKey(task.MallID))
                {
                    xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "未查询到商场配置", task.PostRefId);
                    Loger.GetInstance.LogError("【西瓜券】未查询到商场配置");
                    continue;
                }

                var xiGuaCouponDetail = xiGuaCouponList.FirstOrDefault(x => x.VCode == task.XiGuaVCode);
                if (xiGuaCouponDetail == null)
                {
                    xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "未查询到券投放明细", task.PostRefId);
                    Loger.GetInstance.LogError("【西瓜券】未查询到订单明细");
                    continue;
                }
                if (xiGuaCouponDetail.IsFree) {
                    xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "免费券无需处理", task.PostRefId);
                    continue;
                }
                task.PostRefId = xiGuaCouponDetail.PutInCode;
                if (xiGuaCouponDetail.IsFree)
                {
                    xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "券免费", task.PostRefId);
                    continue;
                }
                if (type == 1)
                {
                    var orderDetail = orderDetailList.FirstOrDefault(x => x.ID == task.OrderDetailID);
                    if (orderDetail == null)
                    {
                        xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "未查询到订单明细", task.PostRefId);
                        Loger.GetInstance.LogError("【西瓜券】未查询到订单明细");
                        continue;
                    }
                    if (orderDetail.ProductPrepaidType != Enum.ProductPrepaidType.Coupon || orderDetail.ProductPlatform != Enum.ProductPlatformEnum.XGCoupon)
                    {
                        xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "当前不是西瓜券订单", task.PostRefId);
                        continue;
                    }
                    var res = await CouponBuyService.GetInstance.Execute(new ThirdParty.Service.Impl.XGCoupon.Request.CouponBuyRequest
                    {
                        code = task.XiGuaVCode,
                        organizationRefId = dictConfig[task.MallID].OrganizationRefId,
                        outBizNo = task.McVCode,
                        payAmount = (Math.Round(orderDetail.SubTotalPrice * 100 / orderDetail.Quantity) / 100).ToString(),
                        payTime = TimeStampHelper.GetTimeStampForMilliseconds(orderDetail.CreateTime).ToString(),
                        templateRefId = xiGuaCouponDetail.CouponCode
                    }, dictConfig[task.MallID], task.McVCode);
                    if (!res.isSuccess())
                    {
                        xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "团券失败", task.PostRefId);
                        Loger.GetInstance.LogError("【西瓜券】团券失败:" + task.ID);
                        continue;
                    }
                    xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "团券成功", task.PostRefId);
                    continue;
                }
                else if (type == 2)
                {
                    var returnOrder = returnOrders.FirstOrDefault(x => x.ReturnOrderDetailID == task.OrderDetailID);
                    var res = await CouponRefundService.GetInstance.Execute(new ThirdParty.Service.Impl.XGCoupon.Request.CouponRefundRequest
                    {
                        code = task.XiGuaVCode,
                        organizationRefId = dictConfig[task.MallID].OrganizationRefId,
                        outBizNo = task.McVCode,
                        refundAmount = returnOrder.ReturnAmount.ToString(),
                        refundTime = TimeStampHelper.GetTimeStampForMilliseconds(returnOrder.ReturnedTime.Value).ToString(),
                        templateRefId = xiGuaCouponDetail.CouponCode
                    }, dictConfig[task.MallID], task.McVCode);
                    if (!res.isSuccess())
                    {
                        xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "退券失败", task.PostRefId);
                        Loger.GetInstance.LogError("【西瓜券】退券失败:" + task.ID);
                        continue;
                    }
                    xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "退券成功", task.PostRefId);
                    continue;
                }

                xiGuaCouponBuyTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "参数错误", task.PostRefId);
            }
            return JobResponse<string>.Ok("执行成功");
        }
    }
}
