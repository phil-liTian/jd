using Mc.Cinema.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 影院 券权益
    /// </summary>
    //[ParameterCheck(false)]
    public class McCouponDiscountService : CinemaServiceBase, IDiscountService
    {
        public McCouponDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            if (request.BuyCount <= 0 || request.UID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var cinemaConfig = await cinemaConfigRepo.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.OpenStatus == Cinema.Enum.CinemaOpenStatus.Normal);
            if (cinemaConfig == null)
            {
                result.Code = CodeEnum.CinemaConfigNotExist.GetValue();
                result.Message = CodeEnum.CinemaConfigNotExist.GetDesc();
                return result;
            }
            if (cinemaConfig.CouponAllowance.CouponType < 1 && cinemaConfig.CouponAllowance.UseCouponEndInterval <= 0)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc() + ":未开启";
                return result;
            }

            if (cinemaConfig.CouponAllowance.RemainPrize <= 0 )
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "电影券优惠预算不足,无法使用";
                return result;
            }

            if (cinemaConfig.CouponAllowance.IsDeadline && cinemaConfig.CouponAllowance.StartTime.HasValue && cinemaConfig.CouponAllowance.EndTime.HasValue)
            {
                if (DateTime.Now < cinemaConfig.CouponAllowance.StartTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "电影券优惠未开始";
                    return result;
                }
                if (DateTime.Now > cinemaConfig.CouponAllowance.EndTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "电影券优惠已结束";
                    return result;
                }
            }

            if (cinemaConfig.CouponAllowance.CouponType == 0 || cinemaConfig.CouponAllowance.CouponType == 1)
            {

            }
            else
            {
                if ((decimal)request.NeedPayAmount < cinemaConfig.CouponAllowance.UseCouponStartInterval)
                    result.Data.NeedMany = 1;
                else if ((decimal)request.NeedPayAmount <= cinemaConfig.CouponAllowance.UseCouponEndInterval &&
                         (decimal)request.NeedPayAmount > cinemaConfig.CouponAllowance.UseCouponStartInterval)
                    result.Data.NeedMany = 2;
            }
            //else
            //{
                //result.Code = CodeEnum.Fail.GetValue();
                //result.Message = CodeEnum.Fail.GetDesc() + ":单张电影票价格超出";
                //return result;
            //}
            result.Data.ShowType = 2;
            result.Data.IsShow = true;//展示
            //result.Data.SelectedMaxCount = park.CouponLimitType == 1 ? (park.CouponUseNumber - couponUseNumber) : (park.CouponLimitType == 2 ? park.CouponUseNumberEveryTime : 0);

            try
            {
                var couponRequest = new GetMyCouponListParam()
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                    // CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.ExchangeVoucher, CouponCenter.Enum.CardVoucherType.Vouchers },
                    UseState = CouponCenter.Enum.UseCouponState.Normal,
                    SearchType = 2,
                    MinID = 0,
                    PageSize = 200,
                    JoinShopIDList = new List<long> { request.ShopID },
                    Verification = CouponCenter.Enum.VerificationType.ShopVerification,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Cinema
                };
                if(cinemaConfig.CouponAllowance.CouponType == 0 || cinemaConfig.CouponAllowance.CouponType ==1)
                {
                    // 使用代金券  之前都是代金券
                    couponRequest.CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.Vouchers };
                }
                else
                {
                    couponRequest.CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.ExchangeVoucher };                   
                }
                if(cinemaConfig.CouponAllowance.CouponType == 3 && result.Data.NeedMany < 1)
                {
                    result.Data.IsShow = false;
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "电影券金额限制配置,无法使用券优惠";
                    return result;
                }
                // TODO:标准版停车券接入
                var couponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(couponRequest);
                if (couponList.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                {
                    result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                    result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                    return result;
                }

                if (couponList.Data != null)
                {
                    foreach (var item in couponList.Data.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
                    {
                        //item.Type //1|代金券,3|兑换券
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = item.VCode;
                        if(item.Type == CouponCenter.Enum.CardVoucherType.ExchangeVoucher)
                        {
                            // 单张电影票价大于等于NotUseCouponInterval时，不可使用抵扣券
                            if ((decimal)request.NeedPayAmount > cinemaConfig.CouponAllowance.NotUseCouponInterval)//超出设置，场次券不显示
                                continue;
                            if ((decimal)request.NeedPayAmount > cinemaConfig.CouponAllowance.UseCouponEndInterval)//超出区间最大设置，场次券不可用
                                continue;
                            
                            m.Amount = (int)request.NeedPayAmount;
                            if(result.Data.NeedMany ==2)
                            {
                                m.Amount = (int)(request.NeedPayAmount / 2);
                            }
                            m.RightsType = 2;

                            if (cinemaConfig.CouponAllowance.RemainPrize < request.NeedPayAmount)
                            {
                                result.Data.IsShow = false;
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = "电影券优惠预算不足,无法使用";
                                return result;
                            }
                        }
                        else if (item.Type == CouponCenter.Enum.CardVoucherType.Vouchers)
                        {
                            if (request.NeedPayAmount * request.BuyCount < item.ReduceMoney)//不满足条件，跳过
                                continue;
                            m.Amount = (int)Math.Round(item.ReduceMoney.Value * 100);
                            m.RightsType = 0;
                        }
                        m.Minutes = 0;
                        m.RightsName = item.Name;
                        if(result.Data.RightsList.Count>0)
                        {
                            var amounts = result.Data.RightsList.Sum(o => o.Amount);
                            if (cinemaConfig.CouponAllowance.RemainPrize > (amounts + m.Amount))
                            {
                                result.Data.RightsList.Add(m);
                            }
                            else
                            {
                                break;
                            }
                        }
                        else
                        {
                            if (cinemaConfig.CouponAllowance.RemainPrize > m.Amount)
                            {
                                result.Data.RightsList.Add(m);
                            }
                            else
                            {
                                result.Data.IsShow = false;
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = "电影券优惠预算不足,无法使用";
                                return result;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                result.Data.RightsList.Add(new RightsModel());
                return result;
            }

            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无电影券可用";
            if (cinemaConfig.CouponAllowance.CouponType == 3)
                result.Data.PanelTips = result.Data.NeedMany == 1 ? "" : $"一张电影票需要{result.Data.NeedMany}张电影兑换券进行抵扣";
            return result;
        }

        /// <summary>
        /// 核销积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            CinemaOrder order = null;
            try
            {
                order = await cinemaOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightIds = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightIds))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightIds = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes; 
                }
                if (!string.IsNullOrWhiteSpace(rightIds))
                {
                    if (Mc.Util.Version.IsSPMall(request.MallID))
                    {                  
                        var isSuccess = await cinemaConfigRepo.ModifyCouponAllowance(mallID: order.MallID, shopID: order.ShopID, amount: -(long)amount);
                        if (!isSuccess)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "电影券剩余预算不足";
                            return result;
                        }

                        var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                        rightIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                        var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
                        {
                            MallID = request.MallID,
                            MallName = order.MallName,
                            ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Cinema,
                            ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                            IsAllSuccess = true,
                            OperatorID = request.UID,
                            OperatorName = "电影院-商场",//核销商场名称
                            UseInfoList = useInfoList,
                            UseShopID = order.ShopID,
                            UseShopName = order.ShopName,
                            OrderNo = order.OrderTradeNo
                        });
                        result.Code = (int)couponPostResponse.Code;
                        result.Message = couponPostResponse.Message;
                    }
                    if (result.Code == 1)
                    {
                        rightIds.Split(',').ToList().ForEach(x =>
                            couponAllowanceUseInfoRepo.InsertAsync(new CouponAllowanceUseInfo(order.MallID, order.ShopID, order.UID, order.Mobile, couponCode: x)));

                        await Insert_Budget(mallid: order.MallID, shopid: order.ShopID, cinemaID: order.CinemaID, useType: 2,
                                            adjustmentAmount: -(long)amount, creatorID: 0, creator: "use");
                    }
                    else
                    {
                        // 核销失败
                        await cinemaConfigRepo.ModifyCouponAllowance(mallID: order.MallID, shopID: order.ShopID, amount: (long)amount);
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }

            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 回滚积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            CinemaOrder order = null;
            try
            {
                order = await cinemaOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                    rightModel.RightsID.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = request.MallID, VCode = x, CancelDesc = "业务流程失败撤销" }));
                    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
                    {
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Cinema,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                        ChangePeopleID = request.UID,
                        ChangePeople = "电影院-商场",
                        CouponInfoList = couponInfoList,
                    });

                    result.Code = (int)couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;

                    if (result.Code == 1)
                    {
                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                                couponAllowanceUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.ShopID == order.ShopID && u.CouponCode == x));
                        await cinemaConfigRepo.ModifyCouponAllowance(mallID: order.MallID, shopID: order.ShopID, amount: (long)rightModel.Amount);
                        await Insert_Budget(mallid: order.MallID, shopid: order.ShopID, cinemaID: order.CinemaID, useType: 2,
                                            adjustmentAmount: (long)rightModel.Amount, creatorID: 0, creator: "use");
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
