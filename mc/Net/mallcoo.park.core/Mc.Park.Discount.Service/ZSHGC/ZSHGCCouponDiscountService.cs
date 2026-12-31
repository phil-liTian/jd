using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class ZSHGCCouponDiscountService : BaseDiscountService, IDiscountService
    {
        static readonly int pageSize = 200;

        public ZSHGCCouponDiscountService(long mallID)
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
            result.Data.SelectedMaxCount = park.CouponLimitType == 1 ? (park.CouponUseNumber - couponUseNumber) : (park.CouponLimitType == 2 ? park.CouponUseNumberEveryTime :0);

            try
            {
              
                if (Mc.Util.Version.IsSPMall(request.MallID))
                {
                    // TODO:标准版停车券接入
                    var couponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.ParkingTicket },
                        UseState = CouponCenter.Enum.UseCouponState.Normal,
                        SearchType = 2,
                        MinID = 0,
                        PageSize = pageSize
                    });
                    if (couponList.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                    {
                        result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                        result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                        return result;
                    }

                    if (couponList.Data != null)
                    {
                        foreach (var item in couponList.Data.OrderByDescending(x => x.InsteadTime).ThenByDescending(x => x.InsteadMoney).ThenBy(x => x.OverdueTime))
                        {
                            RightsModel m = new RightsModel();
                            m.OrderRecord = request.OrderRecord;
                            m.RightsID = item.VCode;
                            m.Amount = (int)Math.Round(item.InsteadMoney * 100);
                            m.Minutes = (int)item.InsteadTime;
                            m.RightsType = item.InsteadMoney > 0 ? 0 : 1;
                            m.RightsName = item.Name;
                            result.Data.RightsList.Add(m);
                        }
                    }
                }
                else
                {
                    var couponList = await McApi.GetInstance.GetApiParkCoupon(new GetParkCouponRequest() { MallID = request.MallID, UID = request.UID });
                    if (couponList.Code == Mall.Code.CodeEnum.Fail.GetValue())
                    {
                        result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                        result.Message = Mall.Code.CodeEnum.Fail.GetDesc();
                        return result;
                    }

                    foreach (var item in couponList.Data.OrderByDescending(x => x.time).ThenByDescending(x => x.amount).ThenBy(x => x.et))
                    {
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = item.cid.ToString();
                        m.Amount = (int)Math.Round(item.amount * 100);
                        m.Minutes = item.time;
                        m.RightsType = item.amount > 0 ? 0 : 1;
                        m.RightsName = item.n;
                        result.Data.RightsList.Add(m);

                    }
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
            result.Data.ListTips = result.Data.RightsList.Count > 0 ? "请选择，" + result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
            result.Data.PanelTips = park.CouponLimitType == 1 ? "每日可使用" + park.CouponUseNumber + "张停车券" : (park.CouponLimitType == 2 ? "每次可使用" + park.CouponUseNumberEveryTime + "张停车券" : "");
            result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && park.CouponIsIntellegent;
            result.Data.IntellegentType = 1;
            var temp = new
            {
                canExceed = park.CouponCanExceed
            };
            result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);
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
                if (!string.IsNullOrWhiteSpace(rightIds) && (amount > 0 || minutes > 0))
                {
                    #region 检验使用数量
                    var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
                    if (park == null)
                    {
                        result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                        result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                        return result;
                    }
                    
                    if (park.CouponLimitType != 0)
                    {
                        if (park.CouponLimitType == 2)
                        {
                            if (rightIds.Split(',').Length > park.CouponUseNumberEveryTime)
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = $"本次使用停车券数量有误（{rightIds.Split(',').Length}）";
                                return result;
                            }
                        }
                        else if (park.CouponLimitType == 1)
                        {
                            var couponUseNumber = await parkCouponLogRepo.GetCouponUseNumber(request.MallID, request.ParkID, request.UID, DateTime.Now);
                            if (couponUseNumber >= park.CouponUseNumber)
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = $"本日使用停车券数量已满（{couponUseNumber}）";
                                return result;
                            }
                        }
                    }
                    #endregion
                    if (Mc.Util.Version.IsSPMall(request.MallID))
                    {
                        var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                        rightIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                        var checkRes = await CouponService.CheckCouponInfo(request.MallID, request.UID, rightIds.Split(',').ToList(), amount, minutes);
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
                            OrderNo = order.OrderTradeNo
                        });
                        result.Code = (int)couponPostResponse.Code;
                        result.Message = couponPostResponse.Message;
                    }
                    else
                    {
                        // 核销券
                        var couponPostResponse = await McApi.GetInstance.VerifyParkCoupon(new VerifyCouponRequest()
                        {
                            cidStr = EncryptHelper.WyDesEncrypt(rightIds, "maoku!@#"),
                            desStatus = "Used"
                        });
                        result.Code = couponPostResponse.Code;
                        result.Message = couponPostResponse.Message1;
                    }
                    if (result.Code == 1)
                    {
                        rightIds.Split(',').ToList().ForEach(x =>
                            parkCouponLogRepo.InsertAsync(new ParkCouponLog(mallID: order.MallID, parkId: order.ParkID, uid: order.UID, openId: order.OpenId, couponCode: x)));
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
            finally
            {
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
                    if (Mc.Util.Version.IsSPMall(request.MallID))
                    {
                        var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                        rightModel.RightsID.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = request.MallID, VCode = x, CancelDesc = "业务流程失败撤销" }));
                        var couponPostResponse = await Discount.Service.CouponService.CouponRollBack(request.UID, "车场系统", CouponCenter.Enum.CouponChangeChannelV2.Parking, couponInfoList);
                        result.Code = (int)couponPostResponse.Code;
                        result.Message = couponPostResponse.Message;
                    }
                    else
                    {
                        // 核销券
                        var couponPostResponse = await McApi.GetInstance.VerifyParkCoupon(new VerifyCouponRequest()
                        {
                            cidStr = EncryptHelper.WyDesEncrypt(rightModel.RightsID, "maoku!@#"),
                            desStatus = "Normal"
                        });

                        result.Code = couponPostResponse.Code;
                        result.Message = couponPostResponse.Message1;
                    }
                    if (result.Code == 1)
                    {
                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                                parkCouponLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
               
            }
            return result;
        }

    }
}
