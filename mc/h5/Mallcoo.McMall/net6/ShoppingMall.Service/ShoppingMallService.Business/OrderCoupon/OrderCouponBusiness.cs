using Mc.PayCenter.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Task;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public class OrderCouponBusiness
    {
        #region GetInstance

        private static Lazy<OrderCouponBusiness> _instance = new Lazy<OrderCouponBusiness>(() => new OrderCouponBusiness());
        public static OrderCouponBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region Init Repo

        /// <summary>
        /// 订单发券任务
        /// </summary>
        SendCouponTaskRepository sendCouponTaskRepo => RepositoryContainer.Resolve<SendCouponTaskRepository>();

        /// <summary>
        /// 券订单明细 仓储
        /// </summary>
        CouponOrderDetailRepository cODetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        /// <summary>
        /// 订单券过期自动退款 仓储
        /// </summary>
        CouponAutoRefundTaskRepository couponAutoRefundTaskRep => RepositoryContainer.Resolve<CouponAutoRefundTaskRepository>();

        private static XiGuaCouponBuyTaskRepository xiGuaCouponBuyTaskRep => RepositoryContainer.Resolve<XiGuaCouponBuyTaskRepository>();

        private static InvoiceTaskCommonRepository invoiceTaskRep => RepositoryContainer.Resolve<InvoiceTaskCommonRepository>();

        #endregion

        #region 电子券任务

        public void AddTask(long orderID, List<long> pidList)
        {
            SendCouponTask task = new SendCouponTask()
            {
                OrderID = orderID,
                PIDList = pidList
            };

            sendCouponTaskRepo.Insert(task);
        }

        #endregion

        #region 券订单明细相关

        /// <summary>
        /// 券作废 - 根据订单明细ID作废所有冻结状态下的券
        /// 因为一个订单明细只可能同时存在一个退款，所以所有冻结的券一定是当前审核通过的退款单
        /// 一定不能要求全部成功,能作废多少算多少的原则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dateSource"></param>
        /// <param name="orderDetailID"></param>
        public void CancelCouponByOrderDetailId(Order order, long mallID, long uid, string uName, int dateSource, long orderDetailID, ReturnOrder orderReturn)
        {
            var couponOrderDetails = cODetailRep.GetList(x => x.OrderDetailID == orderDetailID);

            var allFreezedCouponOrderDetails = couponOrderDetails.Where(x => x.CODetailStatus == CODetailStatus.Freezed).ToList();
            if (allFreezedCouponOrderDetails.Count <= 0)
            {
                return;//不存在冻结状态下的券订单明细，则无需作废券
            }
            //抖音码不需要退
            if (order.OrderType == OrderType.TiktokCode)
            {
                var ids = allFreezedCouponOrderDetails.Select(x => x.ID).ToList();
                cODetailRep.UpdateMany(x => ids.Contains(x.ID), u => u.Set(x => x.CODetailStatus, CODetailStatus.Returned));
                return;
            }


            var toCancelBusIds = allFreezedCouponOrderDetails.Select(x => x.BusinessID).Distinct().ToList();
            foreach (var bus in allFreezedCouponOrderDetails)
            {
                var request = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam()
                {
                    IsAllSuccess = false,//一定不能要求全部成功,能作废多少算多少的原则
                    MallID = mallID,
                    //UID = uid,//不填写，因如果有商场合并后 用户的userid 更新了，导致接口调用失败
                    BussinessID = bus.BusinessID,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                    ChangePeopleID = uid,
                    ChangePeople = string.IsNullOrEmpty(uName) ? "电商作废" : uName,
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dateSource)
                };

                var cancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessIDSync(request);

            }
            //CouponOrderDetail状态更新为已退款
            cODetailRep.UpdateMany(x => toCancelBusIds.Contains(x.BusinessID), u => u.Set(x => x.CODetailStatus, CODetailStatus.Returned));

            #region 生成自动过期退任务

            var couponOrderDetail = allFreezedCouponOrderDetails.FirstOrDefault();
            var isExpireAutoRefund = couponOrderDetail.ExpireAutoRefund;

            if (isExpireAutoRefund)
            {
                CouponAutoRefundTask refundTask = couponAutoRefundTaskRep.Get(x => x.OrderDetailID == orderDetailID);

                if (refundTask != null)
                {
                    if (refundTask.IsProcessing || refundTask.IsSuccess)
                    {
                        return;
                    }
                    else
                    {
                        //重置任务
                        couponAutoRefundTaskRep.UpdateOne(x => x.ID == refundTask.ID, u => u.Set(x => x.ExcuteCount, 0));
                    }
                }
                else
                {
                    refundTask = new CouponAutoRefundTask()
                    {
                        MallID = couponOrderDetail.MallID,
                        ShopID = couponOrderDetail.ShopID,
                        UID = couponOrderDetail.UserID,
                        OrderID = couponOrderDetail.OrderID,
                        OrderDetailID = orderDetailID
                    };
                    couponAutoRefundTaskRep.Insert(refundTask);
                }
            }

            invoiceTaskRep.UpdateOne(x => x.OrderID == order.ID, x => x.Set(x => x.ExecuteTime, DateTime.Now.AddMinutes(1)).Set(x => x.ExecuteCount, 0));

            #endregion
        }

        #endregion


        /// <summary>
        /// 券冻结
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dateSource"></param>
        /// <param name="busIds"></param>
        public List<string> FreezeCouponByBusinesIds(long mallID, long uid, string uName, int dateSource, List<string> busIds)
        {
            var busIdList = new List<string>();
            foreach (var busId in busIds)
            {

                var request = new Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
                {
                    IsAllSuccess = true,//要求全部冻结成功，否则认为失败
                    MallID = mallID,
                    UserID = uid,
                    BussinessID = busId,
                    IsFreeze = true,//冻结
                    ChangePeopleID = uid,
                    ChangePeople = string.IsNullOrEmpty(uName) ? "电商申请售后" : uName,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dateSource)
                };
                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(request);
                if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && checkCancelRes.Data.IsSuccess)
                {

                    //冻结成功后，需要同步冻结CouponOrderDetail的状态
                    cODetailRep.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Freezed));
                    busIdList.Add(busId);
                }
                else
                {
                    break;
                }
            }
            return busIdList;
        }

        /// <summary>
        /// 获取订单明细下可以冻结并用于退款的BusinessId集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public List<string> GetCanFreezeBusinessIds(long mallID, long uid, long orderDetailId)
        {
            var result = new List<string>();

            var allSentCouponOrderDetails = cODetailRep.GetList(x => x.OrderDetailID == orderDetailId
            //&& x.CODetailStatus == Enum.CODetailStatus.Sent//只有发放成功的券可以售后
            && x.CODetailStatus != CODetailStatus.None
            && x.CODetailStatus != CODetailStatus.Returned
            && x.CODetailStatus != CODetailStatus.SendFail
            && x.AnyRefund);//只有配置了任务退的券才能退

            if (allSentCouponOrderDetails.Count <= 0)
            {
                return result;
            }

            var couponOrderDetailDic = allSentCouponOrderDetails.GroupBy(x => x.BusinessID).ToDictionary(x => x.Key);

            var allBusIds = allSentCouponOrderDetails.Select(x => x.BusinessID).Distinct().ToList();

            var request = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckCancelByBusinessIDsParam()
            {
                MallID = mallID,
                UID = uid,
                BussinessIDs = allBusIds
            };

            var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckCancelByBusinessIDs(request);
            if (checkCancelRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return result;
            }
            foreach (var busId in allBusIds)
            {
                var allVCodeByBusId = checkCancelRes.Data.Where(x => x.BussinessID == busId).ToList();

                //转赠的VCode不会返回，所以需要校验数量是否一致，以确保存在转赠的不能退款
                if (couponOrderDetailDic[busId].ToList().Count != allVCodeByBusId.Count)
                {
                    continue;
                }

                //存在不能退的VCode
                var exsitFail = allVCodeByBusId.Any(x => x.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success);
                if (exsitFail)
                {
                    continue;
                }
                result.Add(busId);//仅返回其下所有VCode全部可冻结的BusinessID
            }
            return result;
        }

        /// <summary>
        /// 冻结解冻
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dataSource"></param>
        /// <param name="freezedBusIds"></param>
        public void ThawCouponByBusinesIds(long mallID, long uid, string uName, int dataSource, List<string> freezedBusIds)
        {
            foreach (var busId in freezedBusIds)
            {
                var request = new Mc.Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
                {
                    IsAllSuccess = false,//不要求全部成功
                    MallID = mallID,
                    UserID = uid,
                    BussinessID = busId,
                    IsFreeze = false,//解冻
                    ChangePeopleID = uid,
                    ChangePeople = string.IsNullOrEmpty(uName) ? "电商解冻" : uName,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dataSource)
                };
                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(request);
                if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && checkCancelRes.Data.IsSuccess)
                {

                    //解冻成功后，需要同步解冻CouponOrderDetail的状态
                    cODetailRep.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Sent));
                }
                else
                {
                    //解冻失败，暂时不处理
                }

            }

        }
    }
}
