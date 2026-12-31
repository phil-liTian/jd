using Mc.UniqueCode.Client;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 猫酷电子券
    /// </summary>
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

        private OrderCouponBusiness()
        { }

        SpecCouponRepository SpecCouponRep
        {
            get { return RepositoryContainer.Resolve<SpecCouponRepository>(); }
        }

        CouponOrderDetailRepository CODetailRepo
        {
            get { return RepositoryContainer.Resolve<CouponOrderDetailRepository>(); }
        }

        OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 券解冻任务
        /// </summary>
        private static CouponOrderThawTaskRepository couponOrderThawTaskRep => RepositoryContainer.Resolve<CouponOrderThawTaskRepository>();
        #region 券订单明细相关接口

        /// <summary>
        /// 根据订单ID集合获取所有有效的券
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<CouponOrderDetail> GetDataByOrderIds(List<long> orderIds)
        {
            return CODetailRepo.GetList(x => orderIds.Contains(x.OrderID) && (x.CODetailStatus != CODetailStatus.None || x.CODetailStatus != CODetailStatus.SendFail) && string.IsNullOrEmpty(x.VCode) == false);
        }

        /// <summary>
        /// 获取发放成功的券订单明细数据
        /// </summary>
        /// <param name="orderDetailID"></param>
        /// <returns></returns>
        public List<CouponOrderDetail> GetValidDataByOrderDetailID(long orderDetailID)
        {
            return CODetailRepo.GetList(x => orderDetailID == x.OrderDetailID && string.IsNullOrEmpty(x.VCode) == false);
        }

        /// <summary>
        /// 获取订单明细下可以冻结并用于退款的BusinessId集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public Result<List<string>> GetCanFreezeBusinessIds(long mallID, long uid, long orderDetailId)
        {
            var result = new Result<List<string>>() { Data = new List<string>() };

            var allSentCouponOrderDetails = CODetailRepo.GetList(x => x.OrderDetailID == orderDetailId
            //&& x.CODetailStatus == Enum.CODetailStatus.Sent//只有发放成功的券可以售后
            && x.CODetailStatus != Enum.CODetailStatus.None
            && x.CODetailStatus != Enum.CODetailStatus.Returned
            && x.CODetailStatus != Enum.CODetailStatus.SendFail
            && x.AnyRefund);//只有配置了任务退的券才能退

            if (allSentCouponOrderDetails.Count <= 0)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "所有券都不可退";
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
            if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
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
                    result.Data.Add(busId);//仅返回其下所有VCode全部可冻结的BusinessID
                }


            }
            else
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = checkCancelRes.Message;
            }

            return result;

        }

        /// <summary>
        /// 冻结券
        /// 强校验模式，要求全部冻结成功，否则认为失败
        /// data: 仅返回全部冻结成功的BussinessID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dateSource"></param>
        /// <param name="busIds">所有可退的BussinessID集合</param>
        /// <param name="maxFreezeCount">最大冻结数量，用于支持部分退款时的冻结</param>
        /// <returns></returns>
        public Result<List<string>> FreezeCouponByBusinesIds(long mallID, long uid, string uName, int dateSource, List<string> busIds, int maxFreezeCount = 0)
        {
            var result = new Result<List<string>>() { Data = new List<string>() };

            foreach (var busId in busIds)
            {
                if (maxFreezeCount > 0 && result.Data.Count == maxFreezeCount)
                {
                    break;//已达最大冻结数量后，不再继续冻结
                }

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
                    result.Data.Add(busId);

                    //冻结成功后，需要同步冻结CouponOrderDetail的状态
                    CODetailRepo.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Freezed));

                }
                else
                {
                    //冻结失败，暂时不处理
                }
            }

            return result;
        }

        /// <summary>
        /// 解冻券
        /// 弱校验模式，不需要知道是否都解冻成功
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dateSource"></param>
        /// <param name="busIds"></param>
        /// <returns></returns>
        public Result<List<string>> ThawCouponByBusinesIds(long mallID, long uid, string uName, int dateSource, List<string> busIds)
        {
            var result = new Result<List<string>>() { Data = new List<string>() };

            foreach (var busId in busIds)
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
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dateSource)
                };
                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(request);
                if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && checkCancelRes.Data.IsSuccess)
                {
                    result.Data.Add(busId);

                    //解冻成功后，需要同步解冻CouponOrderDetail的状态
                    CODetailRepo.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Sent));

                }
                else
                {
                    //解冻失败，暂时不处理
                }

            }

            return result;
        }

        /// <summary>
        /// 根据订单明细来解冻券
        /// 同一个时间内，一笔订单明细不可能存在多个未完成的退款单，所以当前冻结状态下的CouponOrderDetail一定属于同一笔退款下的
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="dateSource"></param>
        /// <param name="orderDetailID"></param>
        public void ThawCouponByOrderDetailId(long mallID, long uid, string uName, int dateSource, OrderDetail orderDetail)
        {
            var allFreezedCouponOrderDetails = CODetailRepo.GetList(x => x.OrderDetailID == orderDetail.ID && x.CODetailStatus == Enum.CODetailStatus.Freezed);

            if (allFreezedCouponOrderDetails.Count <= 0)
            {
                return;//不存在冻结状态下的券订单明细，无需解冻
            }

            var allBusIds = allFreezedCouponOrderDetails.Select(x => x.BusinessID).Distinct().ToList();

            foreach (var busId in allBusIds)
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
                    ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dateSource)
                };
                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(request);
                //TODO: 本期不处理解冻失败的情况
                if (checkCancelRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && checkCancelRes.Data.IsSuccess)
                {
                    //解冻成功后，需要同步解冻CouponOrderDetail的状态
                    CODetailRepo.UpdateMany(x => x.BusinessID == busId, u => u.Set(x => x.CODetailStatus, CODetailStatus.Sent));

                }
                else
                {
                    //解冻失败，暂时不处理
                }
                //添加券解冻任务
                if (orderDetail.ProductPrepaidType == ProductPrepaidType.Coupon)
                {
                    var orderExpand = orderExpandRep.Get(x => x.OrderID == orderDetail.OrderID) ?? new OrderExpand();
                    if (orderExpand.ThawType == ThawTypeEnum.CouponVerify)
                    {
                        couponOrderThawTaskRep.InsertTask(orderDetail.MallID, orderDetail.OrderID, orderExpand);
                    }
                }
            }
        }

        #endregion

        #region 券与商品规格相关接口

        /// <summary>
        /// 根据商品ID获取有效投放的SpecCoupon数据
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public List<SpecCoupon> GetSpecCouponByPID(long pid)
        {
            return SpecCouponRep.GetList(x => x.ProductID == pid && x.PutInID > 0 && x.Status == Mc.Mall.Enum.Status.Normal);
        }



        #endregion

        /// <summary>
        /// 根据BusId 获取
        /// </summary>
        /// <param name="orderDetailId"></param>
        /// <param name="freezedBusIds"></param>
        /// <returns></returns>
        internal List<CouponOrderDetail> GetByBusIds(long orderDetailId, List<string> freezedBusIds)
        {
            return CODetailRepo.GetList(x => x.OrderDetailID == orderDetailId && freezedBusIds.Contains(x.BusinessID));
        }

        /// <summary>
        /// 获取券订单明细数据
        /// </summary>
        /// <param name="orderDetailID"></param>
        /// <returns></returns>
        public List<CouponOrderDetail> GetByOrderDetailID(long orderDetailID)
        {
            return CODetailRepo.GetList(x => orderDetailID == x.OrderDetailID,readPreference:MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

    }
}
