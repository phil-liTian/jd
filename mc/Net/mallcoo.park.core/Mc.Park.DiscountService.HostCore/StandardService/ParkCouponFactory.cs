using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.DiscountService.ContractModel;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using Mc.Park.Entity;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service;
using Mc.CardVoucher.Enum;

namespace Mc.Park.DiscountService.HostCore.StandardService
{
    public class ParkCouponFactory : BasicParkService
    {
        static readonly int pageSize = 200;

        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetParkCoupon(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //result.Data.DisplayOrder = 3;
            result.Data.ShowType = 2;
            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            //if (!park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.Coupon))
            //{
            //    result.Code = Code.CodeEnum.NotSupportParkCoupon.GetValue();
            //    result.Message = Code.CodeEnum.NotSupportParkCoupon.GetDesc();
            //    return result;
            //}
            //？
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
            //else if (park.CouponLimitType == 2 && couponUseNumber >= park.CouponUseNumberEveryTime)
            //{
            //    result.Data.IsShow = true;
            //    result.Data.Status = false;
            //    result.Data.RightsList.Add(new RightsModel());
            //    result.Code = Code.CodeEnum.NotUseParkCouponThisTime.GetValue();
            //    result.Message = Code.CodeEnum.NotUseParkCouponThisTime.GetDesc();
            //    return result;
            //}

            //result.Data = new RightsRuleModel();
            //result.Data.RuleName = "商场停车券";
            result.Data.IsShow = true;//展示
            result.Data.SelectedMaxCount = park.CouponLimitType == 1 ? (park.CouponUseNumber - couponUseNumber) : (park.CouponLimitType == 2 ? park.CouponUseNumberEveryTime :0);
            //result.Data.ListTips = "无停车券可用";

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
                        foreach (var item in couponList.Data.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
                        {
                            RightsModel m = new RightsModel();
                            m.OrderRecord = request.OrderRecord;
                            m.RightsID = item.VCode;
                            m.Amount = (int)Math.Round(item.InsteadMoney * 100);
                            m.Minutes = (int)item.InsteadTime;
                            m.RightsType = item.InsteadMoney > 0 ? 0 : 1;
                            m.RightsName = item.Name;
                            //if (m.RightsType == 0)
                            //{
                            //    m.RightsName = string.Format("{0}元停车抵用券", (m.Amount / (double)100.0).ToString("0.##"));
                            //}
                            //else if (m.RightsType == 1)
                            //{
                            //    m.RightsName = string.Format("{0}停车抵用券", Revert(m.Minutes));
                            //}
                            //else
                            //{
                            //    m.RightsName = "无";
                            //    result.Data.Status = false;//不可用，当权益为0时，展示\不可用
                            //}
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

                    foreach (var item in couponList.Data.OrderByDescending(x => x.amount).ThenByDescending(x => x.time).ThenBy(x => x.et))
                    {
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = item.cid.ToString();
                        m.Amount = (int)Math.Round(item.amount * 100);
                        m.Minutes = item.time;
                        m.RightsType = item.amount > 0 ? 0 : 1;
                        m.RightsName = item.n;
                        //if (m.RightsType == 0)
                        //{
                        //    m.RightsName = string.Format("{0}元停车抵用券", (m.Amount / (double)100.0).ToString("0.##"));
                        //}
                        //else if (m.RightsType == 1)
                        //{
                        //    m.RightsName = string.Format("{0}停车抵用券", Revert(m.Minutes));
                        //}
                        //else
                        //{
                        //    m.RightsName = "无";
                        //    result.Data.Status = false;//不可用，当权益为0时，展示\不可用
                        //}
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

            //if (request.UseParkCouponCodeList?.Count > 0)
            //{
            //    var rightList = result.Data.RightsList;
            //    result.Data.RightsList = rightList.Where(x => request.UseParkCouponCodeList.Contains(x.RightsID)).ToList();
            //}

            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = result.Data.RightsList.Count > 0 ? "请选择，" + result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
            result.Data.PanelTips = park.CouponLimitType == 1 ? "每日可使用" + park.CouponUseNumber + "张停车券" : (park.CouponLimitType == 2 ? "每次可使用" + park.CouponUseNumberEveryTime + "张停车券" : "");
            //result.Data.Status = false;
            result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && park.CouponIsIntellegent;
            result.Data.IntellegentType = 3;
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
        public async Task<DeductStandardRightsResponse> DeductParkCoupon(DeductStandardRightsRequest request)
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
                        //if (desStatus == Mall.Enum.Status.Freezed)
                        //{
                        var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                        rightIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));
                        //request.ParkCouponCodeList.ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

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
                        //}
                        //else
                        //{
                        //    var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                        //    CouponCodes.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = mallID, UserID = uid, VCode = x, CancelDesc = "业务流程失败撤销" }));
                        //    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
                        //    {
                        //        ChangeChannel = CouponChangeChannelV2.Parking,
                        //        ChangePlatform = CouponChangePlatformV2.Web,
                        //        ChangePeopleID = uid,
                        //        ChangePeople = "车场系统",
                        //        CouponInfoList = couponInfoList,
                        //    });

                        //    result.Code = (int)couponPostResponse.Code;
                        //    result.Message = couponPostResponse.Message;
                        //}
                    }
                    else
                    {
                        // 核销券
                        var couponPostResponse = await McApi.GetInstance.VerifyParkCoupon(new VerifyCouponRequest()
                        {
                            cidStr = Mc.Web.Util.Common.DesEncrypt(rightIds/*string.Join(",", request.ParkCouponCodeList)*/, "maoku!@#"),
                            desStatus = "Used"
                            //desStatus = desStatus == Mall.Enum.Status.Freezed ? "Used" : "Normal"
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
                //if (result.Code != 1)
                //{
                //    result.Code = Mc.CardVoucher.Enum.Code.Failure.GetValue();
                //    result.Message = "停车券核销失败";

                //    WriteLog(result, order);
                //    return result;
                //}

            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
                //await WriteLog(result, order, request.OrderRecord);
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="res"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<string> WriteLog(DeductStandardRightsResponse res, ParkFeeOrder order, string orderRecord = null)
        {
            string result = "";

            if (res.Code == 1)
            {
                string desc = string.Format("业务系统--->交易号为:{0}的订单停车券核销成功", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }
            else
            {
                if (order == null) { order = new ParkFeeOrder(); }
                //核销失败时记录到订单中
                order.VerifyStatus = Enum.VerifyStatus.CouponVerifyFail;
                //order.VerifyFailRecord = orderRecord;
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);


                string desc = string.Format("业务系统--->交易号为:{0}的订单停车券核销失败", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, res.Message));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }

            return result;
        }

        /// <summary>
        /// 回滚停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackParkCoupon(RollbackStandardRightsRequest request)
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
                //if (request.ParkCouponCodeList?.Count > 0)
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    if (Mc.Util.Version.IsSPMall(request.MallID))
                    {
                        var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                        rightModel.RightsID.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = request.MallID, VCode = x, CancelDesc = "业务流程失败撤销" }));
                        //request.ParkCouponCodeList.ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = request.MallID, UserID = request.UID, VCode = x, CancelDesc = "业务流程失败撤销" }));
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
                        // 核销券
                        var couponPostResponse = await McApi.GetInstance.VerifyParkCoupon(new VerifyCouponRequest()
                        {
                            cidStr = Mc.Web.Util.Common.DesEncrypt(rightModel.RightsID, "maoku!@#"),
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

                //if (result.Code == 1)
                //{
                //    refundOrder.RefundedFlag.Add(Enum.DeductionType.Coupon.GetValue());
                //    await AddRefundLog(order, refundOrder, "退款服务--->停车券回滚成功");
                //}
                //else
                //{
                //    code = 0;
                //    logList.Add(string.Format("停车券回滚失败，原因：{0}", coupon.Message));
                //    await AddRefundLog(order, refundOrder, string.Format("退款服务--->停车券回滚失败，原因：{0}", coupon.Message));
                //}
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
                //await WriteLog(result, order);
            }
            return result;
        }

        public async Task<string> WriteLog(RollbackStandardRightsResponse res, ParkFeeOrder order)
        {
            string result = "";

            if (res.Code == 1)
            {
                string desc = string.Format("业务系统--->交易号为:{0}的订单停车券回滚成功", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }
            else
            {
                if (order == null) { order = new ParkFeeOrder(); }
                string desc = string.Format("业务系统--->交易号为:{0}的订单停车券回滚失败", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, res.Message));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }

            return result;
        }
    }
}
