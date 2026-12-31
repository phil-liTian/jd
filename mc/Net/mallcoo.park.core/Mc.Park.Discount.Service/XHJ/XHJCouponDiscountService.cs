using MongoDB.Bson;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using NPOI.OpenXmlFormats.Spreadsheet;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Park.Service.ContractModel;
using Mallcoo.Extensions;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 券
    /// </summary>
    [ParameterCheck(true)]
    public class XHJCouponDiscountService : XHJServiceBase, IDiscountService
    {
        static readonly int pageSize = 200;
        static readonly string typeName = "xhjCouponRight";
        static readonly int recordType = 2;

        public XHJCouponDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }
        
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;
            StringBuilder ListTips = new StringBuilder();
            result.Data.IsShow = false;

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                }
                catch (Exception ex) { }
            }

            if (park.IsCouponBindNeed)
            {
                if (!(await CanUseBindCar(park.IsCouponBindNeed, request.MallID, request.UID, PlateNo)))
                {
                    result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                    result.Data.ListTips = !string.IsNullOrWhiteSpace(park.CouponBindNeedDesc) ? park.CouponBindNeedDesc : "绑定车牌才能享受优惠";
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
            }

            try
            {
                // 获取上限配置信息
                var rightSet = await GetCouponRightSet(request.MallID, request.ParkID);
                if (rightSet == null)
                {
                    result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                    result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                    return result;
                }
                var couponUseNumber = await parkCouponLogRepo.GetCouponUseNumber(request.MallID, request.ParkID, request.UID, DateTime.Now);
                if (rightSet.CouponLimitType == 1 && couponUseNumber >= rightSet.CouponUseNumber)
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "您已享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                    result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                    return result;
                }

                // 检查限制
                var res = await CouponRightCheckDiscountUsedInfo(request.MallID, request.ParkID, rightSet, PlateNo, request.Mobile, request.CardTypeID, type: typeName, recordType: recordType);
                if (res.Item1.Code != 1)
                {
                    result.Code = res.Item1.Code;
                    result.Message = res.Item1.Message;
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    result.Data.ListTips = res.Item1.Message;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }

                result.Data.IsShow = true;//展示
                result.Data.SelectedMaxCount = rightSet.CouponLimitType == 1 ? (rightSet.CouponUseNumber - couponUseNumber) : (rightSet.CouponLimitType == 2 ? rightSet.CouponUseNumberEveryTime : 0);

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
                        result.Data.RightsList.Add(m);

                    }
                }

                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? "请选择，" + result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
                result.Data.PanelTips = rightSet.CouponLimitType == 1 ? "每日可使用" + rightSet.CouponUseNumber + "张停车券" : (rightSet.CouponLimitType == 2 ? "每次可使用" + rightSet.CouponUseNumberEveryTime + "张停车券" : "");

                result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && rightSet.CouponIsIntellegent;
                result.Data.IntellegentType = 3;
                var temp = new
                {
                    canExceed = rightSet.CouponCanExceed
                };
                result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);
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
                string rightName = request.RightsName;
                if (string.IsNullOrEmpty(rightIds))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightIds = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                // 检查优惠名称,名称不对，返回核销失败
                if (request.DiscountName.Trim() != rightName.Trim())
                {
                    WriteNLog($"核销失败|Name|{request.MallID}|{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "核销失败|N";
                    return result;
                }
                if (!string.IsNullOrWhiteSpace(rightIds) && (amount > 0 || minutes > 0))
                {
                    var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
                    if (park == null)
                    {
                        result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                        result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                        return result;
                    }
                    string PlateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                    if (park.IsCouponBindNeed)
                    {
                        if (!(await CanUseBindCar(park.IsCouponBindNeed, request.MallID, request.UID, PlateNo)))
                        {
                            result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                            result.Message = "该车牌未绑定当前会员";
                            return result;
                        }
                    }
                    // 获取上限配置信息
                    var rightSet = await GetCouponRightSet(request.MallID, request.ParkID);
                    if (rightSet == null)
                    {
                        result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                        result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                        return result;
                    }
                    #region 检验使用数量


                    if (rightSet.CouponLimitType != 0)
                    {
                        if (rightSet.CouponLimitType == 2)
                        {
                            if (rightIds.Split(',').Length > rightSet.CouponUseNumberEveryTime)
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = $"本次使用停车券数量有误（{rightIds.Split(',').Length}）";
                                return result;
                            }
                        }
                        else if (rightSet.CouponLimitType == 1)
                        {
                            var couponUseNumber = await parkCouponLogRepo.GetCouponUseNumber(request.MallID, request.ParkID, request.UID, DateTime.Now);
                            if (couponUseNumber >= rightSet.CouponUseNumber)
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = $"本日使用停车券数量已满（{couponUseNumber}）";
                                return result;
                            }
                        }
                    }

                    // 检查限制
                    InsertXtdDiscountUseInfoModel insertModel = new InsertXtdDiscountUseInfoModel();
                    insertModel.discountName = typeName;
                    insertModel.type = 2;
                    insertModel.minutes = minutes;
                    insertModel.amount = (int)amount;
                    insertModel.rightIds = rightIds;
                    insertModel.orderRecord = request.OrderRecord;
                    insertModel.mobile = request.Mobile;
                    var res = await CouponRightCheckDiscountUsedInfo(request.MallID, request.ParkID, rightSet, PlateNo, request.Mobile, request.CardTypeID, func: InsertDiscountUseInfo, order: order, rightID: rightIds, insertModel: insertModel, recordType: recordType, type: typeName);
                    if (res.Item1.Code != 1)
                    {
                        result.Code = res.Item1.Code;
                        result.Message = res.Item1.Message;
                        return result;
                    }
                    insertID = res.Item2;

                    #endregion
                    if (Mc.Util.Version.IsSPMall(request.MallID))
                    {
                        var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                        var rightIDList = rightIds.Split(',').ToList();
                        rightIDList.ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));
                        
                        // 通过券码获取对应信息
                        // 检查类型，金额，时长，用户信息
                        var couponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
                        {
                            MallID = request.MallID,
                            UserID = request.UID,
                            VCodeList = rightIds.Split(',').ToList(),
                            MinID = 0,
                            PageSize = pageSize
                        });
                        if (couponList.Code == Coupon.API.ClientCode.APIClientCode.Failure || (couponList.Code == Coupon.API.ClientCode.APIClientCode.Success && couponList.Data == null))
                        {
                            result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                            result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                            return result;
                        }
                        //
                        var couponDataList = couponList.Data;
                        if (couponDataList.Count != rightIDList.Count)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "核销失败-2";
                            return result;
                        }
                        double totalAmount = 0;
                        long totalMunite = 0;
                        for (int i = 0; i < couponDataList.Count; i++)
                        {
                            var item = couponDataList[i];
                            if (item.Type != CouponCenter.Enum.CardVoucherType.ParkingTicket)
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = "核销失败-1";
                                return result;
                            }
                            if (item.InsteadMoney > 0)
                            {
                                totalAmount = totalAmount + Math.Round(item.InsteadMoney * 100);
                            }
                            else
                            {
                                totalMunite = totalMunite + item.InsteadTime;
                            }
                        }
                        if (totalAmount != amount || totalMunite != minutes)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "核销失败-3";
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
                            cidStr = EncryptHelper.WyDesEncrypt(rightIds/*string.Join(",", request.ParkCouponCodeList)*/, "maoku!@#"),
                            desStatus = "Used"
                            //desStatus = desStatus == Park.Enum.Status.Freezed ? "Used" : "Normal"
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
                // 删除记录
                if (result.Code != 1 && !string.IsNullOrWhiteSpace(insertID))
                {
                    await jmRightUseInfoRepo.DeleteOneAsync(x => x.ID == insertID);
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

        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    await jmRightUseInfoRepo.DeleteOneAsync(x => x.OrderTradeNo == order.OrderTradeNo && x.RightID == rightModel.RightsID);

                    if (Mc.Util.Version.IsSPMall(request.MallID))
                    {
                        var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                        rightModel.RightsID.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = request.MallID, VCode = x, CancelDesc = "业务流程失败撤销" }));
                        
                        var couponPostResponse = await CouponService.CouponRollBack(request.UID, "车场系统", CouponCenter.Enum.CouponChangeChannelV2.Parking, couponInfoList);
                        result.Code = couponPostResponse.Code;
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
