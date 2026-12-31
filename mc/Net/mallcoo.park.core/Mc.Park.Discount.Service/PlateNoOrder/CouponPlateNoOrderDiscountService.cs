using Mallcoo.Extensions;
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
    /// 停车券
    /// </summary>
    public class CouponPlateNoOrderDiscountService : PlateNoOrderServiceBase, IDiscountService
    {
        XCParkCouponLogRepo xcParkCouponLogRepo = RepositoryContainer.Resolve<XCParkCouponLogRepo>();
        static readonly int pageSize = 200;

        public CouponPlateNoOrderDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        protected string type = "ouponPlateNoOrder";

        protected string LimitType = "V1";

        protected string identify = "plateNo_coupon";

        /// <summary>
        /// 查询优惠 多选券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;
            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                    if (string.IsNullOrEmpty(PlateNo))
                    {
                        PlateNo = (string)extend["Barcode"];
                    }
                }
                catch (Exception ex) { }
            }
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            try
            {
                var couponUseNumber = await xcParkCouponLogRepo.GetCouponUseNumber(request.MallID, request.ParkID, request.UID, 1, DateTime.Now);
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
                var config = await GetRightSetV2(request.MallID, request.ParkID);
                if (config != null)
                {
                    // 检查次数限制,车牌号强制转大写
                    var checkRes = await CheckDiscountUsedInfoV2(config, PlateNo.ToUpper(), request.UID, request.CardTypeID, type: LimitType);
                    if (checkRes.Item1.Code != 1)
                    {
                        return checkRes.Item1;
                    }
                }
                result.Data.IsShow = true;//展示
                result.Data.SelectedMaxCount = park.CouponLimitType == 1 ? (park.CouponUseNumber - couponUseNumber) : (park.CouponLimitType == 2 ? park.CouponUseNumberEveryTime : 0);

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
                        result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc() + "|查停车券";
                        return result;
                    }

                    if (couponList.Data != null)
                    {
                        foreach (var item in couponList.Data.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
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
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc() + "|仅支持标准版|" + request.MallID;
                    return result;
                }

                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && park.CouponIsIntellegent;
                var temp = new
                {
                    canExceed = park.CouponCanExceed
                };
                result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);
                result.Data.IntellegentType = 3;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
                result.Data.PanelTips = park.CouponLimitType == 1 ? "每日可使用" + park.CouponUseNumber + "张停车券" : (park.CouponLimitType == 2 ? "每次可使用" + park.CouponUseNumberEveryTime + "张停车券" : "");
            }
            catch (Exception ex)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                return result;
            }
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
            string insertID = string.Empty;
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
                    if (Mc.Util.Version.IsSPMall(request.MallID))
                    {
                        var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
                        if (park == null)
                        {
                            result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                            result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                            return result;
                        }

                        var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                        rightIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                        var checkCouponRes = await CouponService.CheckCouponInfo(request.MallID, request.UID, rightIds.Split(',').ToList(), amount, minutes);
                        if (checkCouponRes == null || checkCouponRes.Code != 1)
                        {
                            result.Code = checkCouponRes.Code;
                            result.Message = checkCouponRes.Message;
                            return result;
                        }

                        var config = await GetRightSetV2(request.MallID, request.ParkID);
                        if (config != null)
                        {
                            // 检查次数限制,车牌号强制转大写
                            InsertXtdDiscountUseInfoModel insertModel = new InsertXtdDiscountUseInfoModel();
                            insertModel.identify = identify;
                            insertModel.type = 2;
                            insertModel.minutes = minutes;
                            insertModel.amount = (int)amount;
                            insertModel.rightIds = rightIds;
                            insertModel.orderRecord = request.OrderRecord;
                            var plateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                            var checkRes = await CheckDiscountUsedInfoV2(config, plateNo.ToUpper(), request.UID, request.CardTypeID, type: LimitType, func: InsertXtdDiscountUseInfo, order: order, insertModel: insertModel);
                            if (checkRes.Item1.Code != 1)
                            {
                                WriteNLog($"核销失败|CheckDiscountUsedInfo|CouponPlateNoOrder|{request.MallID}|{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");
                                result.Code = checkRes.Item1.Code;
                                result.Message = checkRes.Item1.Message;
                                return result;
                            }
                            insertID = checkRes.Item2;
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
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + "|仅支持标准版|" + request.MallID;
                        return result;
                    }
                    if (result.Code == 1)
                    {
                        rightIds.Split(',').ToList().ForEach(x => 
                            xcParkCouponLogRepo.InsertAsync(new XCParkCouponLog(order.MallID, order.ParkID, order.UID, order.OpenId, x, amount, minutes, 1)));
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
                // 删除记录
                if (result.Code != 1 && !string.IsNullOrWhiteSpace(insertID))
                {
                    await dzDiscountUseInfoRepo.DeleteOneAsync(x => x.ID == insertID);
                    try
                    {
                        NLogFactory.Instance.Warn($"{request.MallID},{insertID},{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");
                    }
                    catch
                    {
                    }
                }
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
                    else
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + "|仅支持标准版|" + request.MallID;
                        return result;
                    }
                    if (result.Code == 1)
                    {
                        await dzDiscountUseInfoRepo.DeleteManyAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.ParkID == request.ParkID &&
                                                x.OrderRecord == request.OrderRecord && x.OrderID == request.OrderId &&
                                                x.RightsName == rightModel.RightsID && x.Identify == identify);
                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                        {
                            xcParkCouponLogRepo.FindOneAndDeleteAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x);
                        });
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
