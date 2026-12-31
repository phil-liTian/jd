using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 定制券
    /// 10126沈阳市府恒隆 
    /// </summary>
    public class HLCouponDiscountService : BaseDiscountService, IDiscountService
    {
        static readonly int pageSize = 200;

        public HLCouponDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;

            if (request.UID == 0)
            {
                result.Data.IsShow = false;
                result.Data.ListTips = "非用户";
                return result;
            }
            if (request.Mobile == Code.CodeEnum.Exception.GetDesc())
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = "";
                m.Amount = 0;
                m.Minutes = 0;
                m.RightsType = 0;
                result.Data.RightsList.Add(m);
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }
            if (request.Bonus == -2)
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"您的会员卡已冻结";
                return result;
            }
            if (string.IsNullOrEmpty(request.RefID) && string.IsNullOrEmpty(request.CardNo))
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"非会员";
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            var couponUseNumber = await parkCouponLogRepo.GetCouponUseNumber(request.MallID, request.ParkID, request.UID, DateTime.Now);
            if (park.CouponLimitType == 1 && couponUseNumber >= park.CouponUseNumber)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "您已享受过优惠了";
                result.Data.RightsList.Add(new RightsModel());
                result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                return result;
            }

            
            result.Data.IsShow = true;//展示
            result.Data.SelectedMaxCount = park.CouponLimitType == 1 ? (park.CouponUseNumber - couponUseNumber) : (park.CouponLimitType == 2 ? park.CouponUseNumberEveryTime : 0);

            Coupon.API.ContractModel.APIResponse<List<GetMyCouponListModel>> getMyCouponRes = new Coupon.API.ContractModel.APIResponse<List<GetMyCouponListModel>>();
            List<GetMyCouponListModel> couponList = new List<GetMyCouponListModel>();
            long lastID = 0;
            try
            {
                do
                {
                    // TODO:标准版停车券接入 按照发券时间倒序排列
                    getMyCouponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.ParkingTicket },
                        UseState = CouponCenter.Enum.UseCouponState.Normal,
                        SearchType = 2,
                        MinID = lastID,
                        PageSize = pageSize
                    });
                    if (getMyCouponRes.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                    {
                        result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                        result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                        return result;
                    }
                    if (getMyCouponRes.Data != null && getMyCouponRes.Data.Count > 0)
                    {
                        couponList.AddRange(getMyCouponRes.Data);
                        lastID = getMyCouponRes.Data.Last().CouponID;
                    }
                }
                while (getMyCouponRes.Data?.Count == pageSize && couponList.Count < pageSize * 5);

                foreach (var item in couponList.OrderBy(x => x.OverdueTime).ThenBy(x => x.InsteadMoney).ThenBy(x => x.InsteadTime))
                {
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = item.VCode;
                    m.Amount = (int)Math.Round(item.InsteadMoney * 100);
                    m.Minutes = (int)item.InsteadTime;
                    m.RightsType = item.InsteadMoney > 0 ? 0 : 1;
                    //m.RightsName = item.Name+"|"+item.OverdueTime+"|"+ item.InsteadTime;
                    m.RightsName = item.Name;
                    result.Data.RightsList.Add(m);
                }
            }
            catch (Exception ex)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                return result;
            }

            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
            result.Data.PanelTips = park.CouponLimitType == 1 ? "每日可使用" + park.CouponUseNumber + "张停车券" : (park.CouponLimitType == 2 ? "每次可使用" + park.CouponUseNumberEveryTime + "张停车券" : "");
            return result;
        }

        /// <summary>
        /// 核销停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightsIds = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightsIds))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightsIds = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightsIds) && (amount > 0 || minutes > 0))
                {
                    var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                    rightsIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                    var checkRes = await CouponService.CheckCouponInfo(request.MallID, request.UID, rightsIds.Split(',').ToList(), amount, minutes);
                    if (checkRes == null || checkRes.Code != 1)
                    {
                        result.Code = checkRes.Code;
                        result.Message = checkRes.Message;
                        return result;
                    }

                    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
                    {
                        MallID = request.MallID,
                        MallName = order.MallName,
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Parking,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                        IsAllSuccess = true,
                        OperatorID = request.UID,
                        OperatorName = "车场-商场",//核销商场名称
                        UseInfoList = useInfoList,
                        OrderNo = request.BusinessID
                    });
                    result.Code = (int)couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;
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
        /// 回滚停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(request.OrderId);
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
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Parking,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                        ChangePeopleID = request.UID,
                        ChangePeople = "车场系统",
                        CouponInfoList = couponInfoList,
                    });

                    result.Code = (int)couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;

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
/*
 【10126】【沈阳市府恒隆】【定制券排序优惠规则】
任务描述
按这个需求来做：

1、最多取1000张，要注意是否有1000张券

2、取出来以后的排序规则：

1）按过期时间正序排，也就是越早过期的越在前

2）再按金额排，同样过期时间的，金额越小越在前。
     */
