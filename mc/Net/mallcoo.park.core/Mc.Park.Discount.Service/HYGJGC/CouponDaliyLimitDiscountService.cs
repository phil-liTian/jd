using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 定制券
    /// 添加每天使用次数限制
    /// </summary>
    public class CouponDaliyLimitDiscountService : BaseDiscountService, IDiscountService
    {
        static readonly int pageSize = 200;

        public CouponDaliyLimitDiscountService(long mallID)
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
            if (request.CardTypeID == 0)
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
            // 获取配置信息
            var couponSets = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
            if (couponSets == null || couponSets.JMRightSetO == null)
            {
                result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                return result;
            }

            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                    if (string.IsNullOrWhiteSpace(PlateNo))
                    {
                        PlateNo = (string)extend["Barcode"];
                    }
                }
                catch (Exception ex) { }
            }

            #region 次数限制

            if (couponSets.JMRightSetO.DailyLimit != 0)
            {
                var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, PlateNo, request.UID, couponSets.JMRightSetO.DailyLimit);
                if (check.Code != 1)
                {
                    result.Code = check.Code;
                    result.Message = check.Message;
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = check.Message;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
            }

            #endregion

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

                    var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
                    if (park == null)
                    {
                        result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                        result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                        return result;
                    }

                    #region 次数限制

                    // 获取配置信息
                    var couponSets = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
                    if (couponSets == null || couponSets.JMRightSetO == null)
                    {
                        result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                        result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                        return result;
                    }

                    var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, order.PlateNo ?? order.Barcode, request.UID, couponSets.JMRightSetO.DailyLimit, "deduction", "", InsertDiscountUseInfo, couponSets.JMRightSetO.DailyLimit != 0, order, rightsIds);
                    if (check.Code != 1)
                    {
                        result.Code = Code.CodeEnum.DayUseLimit.GetValue();
                        result.Message = Code.CodeEnum.DayUseLimit.GetDesc();
                        return result;
                    }

                    #endregion

                    #region 检验使用数量

                    if (park.CouponLimitType != 0)
                    {
                        if (park.CouponLimitType == 2)
                        {
                            if (rightsIds.Split(',').Length > park.CouponUseNumberEveryTime)
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = $"本次使用停车券数量有误（{rightsIds.Split(',').Length}）";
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
                        var rightIDList = rightsIds.Split(',').ToList();
                        rightIDList.ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                        // 通过券码获取对应信息
                        // 检查类型，金额，时长，用户信息
                        var couponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
                        {
                            MallID = request.MallID,
                            UserID = request.UID,
                            VCodeList = rightIDList,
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
                                totalAmount = totalAmount + item.InsteadMoney * 100;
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
                            cidStr = EncryptHelper.WyDesEncrypt(rightsIds/*string.Join(",", request.ParkCouponCodeList)*/, "maoku!@#"),
                            desStatus = "Used"
                            //desStatus = desStatus == Park.Enum.Status.Freezed ? "Used" : "Normal"
                        });
                        result.Code = couponPostResponse.Code;
                        result.Message = couponPostResponse.Message1;
                    }
                    if (result.Code == 1)
                    {
                        rightsIds.Split(',').ToList().ForEach(x =>
                            parkCouponLogRepo.InsertAsync(new ParkCouponLog(mallID: order.MallID, parkId: order.ParkID, uid: order.UID, openId: order.OpenId, couponCode: x)));
                    }
                    else
                    {
                        await jmRightUseInfoRepo.DeleteOneAsync(x => x.OrderTradeNo == order.OrderTradeNo && x.RightID == rightsIds);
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
                        await jmRightUseInfoRepo.DeleteOneAsync(x => x.OrderTradeNo == order.OrderTradeNo && x.RightID == rightModel.RightsID);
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

        #region 辅助

        protected async Task<DiscountService.ContractModel.ResponseModel> CheckDiscountUsedInfo(long mallID, long parkID, string plateNo, long uid, int useLimit
           , string prefixT = "", string type = "", Func<ParkFeeOrder, string, Task<bool>> func = null, bool isNeed = true, ParkFeeOrder order = null, string rightID = "")
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };

            string value_1 = plateNo;
            string prefix = "CouponDaliyLimit" + mallID + "_" + prefixT;
            if (Cache.QualificationDiscountCache.Instance.LockTake(value_1, prefix, 1))
            {
                try
                {
                    if (isNeed)
                    {
                        var checkByPlate = await CheckByPlate(mallID, parkID, plateNo, useLimit, order?.OrderTradeNo);
                        if (checkByPlate.Code != 1)
                        {
                            return checkByPlate;
                        }
                    }
                    if (order != null && func != null)
                    {
                        await func(order, rightID);
                    }
                }
                catch (Exception ex) { }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix);
                }
            }
            else
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = $"该会员({plateNo})使用权益系统未分配";
            }

            return result;
        }


        /// <summary>
        /// 限制车牌次数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long parkID, string plateNo, int useLimit, string orderTradeNo)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            //查询该车牌当天的优惠使用记录
            var useInfoList = await jmRightUseInfoRepo.GetRecordList(mallID, parkID, 0, plateNo, orderTradeNo: orderTradeNo);
            if (useInfoList?.Count >= useLimit)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = $"该车牌使用权益已达到使用上限"; ;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 插入记录,注意订单号排重
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        protected async Task<bool> InsertDiscountUseInfo(ParkFeeOrder order, string rightID)
        {
            JMRightUseInfo useInfo = new JMRightUseInfo();
            useInfo.MallID = order.MallID;
            useInfo.ParkID = order.ParkID;
            useInfo.PlateNo = order.PlateNo;
            useInfo.UID = order.UID;
            useInfo.OrderTradeNo = order.OrderTradeNo;
            useInfo.RightID = rightID;
            useInfo.Status = Park.Enum.Status.Freezed;
            var model = await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderTradeNo == order.OrderTradeNo, useInfo, true);
            return model == null;
        }

        #endregion
    }
}
