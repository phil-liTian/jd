using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Discount.Service;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.ThirdParty;
using MongoDB.Driver.Linq;
using NPOI.SS.Formula.Functions;
using Newtonsoft.Json.Linq;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 大宁国际中心
    /// 积分限制
    /// </summary>
    [ParameterCheck(true)]
    public class DnBonusLimitDiscountService : BaseDiscountService, IDiscountService
    {
        public DnBonusLimitDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                }
                catch (Exception ex) { }
                if (string.IsNullOrWhiteSpace(PlateNo))
                {
                    try
                    {
                        PlateNo = (string)extend["Barcode"];
                    }
                    catch (Exception ex) { }
                }
            }
            //需要的积分
            double needBonus = 0;
            //key:积分 value:金额
            Dictionary<string, double> dic = new Dictionary<string, double>();
            List<BonusLimitSettingConfig> bounusList = null;

            if ((!string.IsNullOrEmpty(request.RefID) || request.CardTypeID > 0) && !string.IsNullOrWhiteSpace(request.Mobile) && request.Bonus > 0 && request.NeedPayAmount > 0)
            {
                string memberLevel = request.CardTitle;
                double needPayAmount = request.NeedPayAmount;
                double parkingMinutes = request.ParkingMinutes;
                double Bonus = request.Bonus;

                DateTime now = DateTime.Now;

                //当前积分规则列表
                var configSet = await bonusLimitSettingRepo.GetModel(request.MallID, request.ParkID);
                if (configSet == null || !(configSet.BonusLimitSettingConfigs?.Count > 0)) 
                {
                    result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                    result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                    return result;
                }
                bounusList = configSet.BonusLimitSettingConfigs.Where(x => x.CardTypeID == request.CardTypeID).ToList();

                IEnumerable<BonusLimitSettingConfig> list = null;

                List<ParkBonusRules> parkBonusRulesList = new List<ParkBonusRules>();
                List<double> bonusConvertTime = new List<double>();
                //积分抵扣金额
                if (bounusList.Count > 0)
                {
                    // 次数限制
                    var canUse = await CheckInfomation(configSet, request.Mobile, PlateNo);
                    if (!canUse)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                        result.Data.Status = false;
                        return result;
                    }
                    //金额和积分进行筛选
                    list = bounusList.Where(x => x.price < needPayAmount && x.socre <= Bonus).OrderByDescending(x => x.price);
                    var tempMax = bounusList.Where(x => x.socre <= Bonus && x.price >= needPayAmount).OrderBy(x => x.price).FirstOrDefault();
                    if (tempMax != null)
                    {
                        dic.Add(tempMax.socre.ToString(), tempMax.price);
                    }
                    foreach (var item in list)
                    {
                        dic.Add(item.socre.ToString(), item.price);
                    }
                }
                else
                {
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    return result;
                }
            };
            result.Data.ShowType = 1;
            result.Data.IsShow = true;//展示

            foreach (KeyValuePair<string, double> item in dic)
            {
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = item.Key;
                m.Amount = (int)item.Value;
                m.Minutes = 0;
                m.RightsType = 0;
                m.RightsName = string.Format("{0}积分抵扣{1}元", item.Key, (m.Amount / (double)100.0).ToString("0.##"));
                if (result.Data.RightsList.Count == 0)
                {
                    result.Data.ListTips = $"{item.Key}积分可用";
                }
                result.Data.RightsList.Add(m);
            }
            if (result.Data.RightsList.Count > 0)
            {
                result.Data.Status = true;
            }
            else
            {
                result.Data.Status = false;
                result.Data.ListTips = $"您的积分不足";
            }
            return result;
        }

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

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    var configSet = await bonusLimitSettingRepo.GetModel(request.MallID, request.ParkID);
                    if (configSet == null || !(configSet.BonusLimitSettingConfigs?.Count > 0))
                    {
                        result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                        return result;
                    }

                    if (order.PayType == Park.Enum.PayType.AliNoSec && order.PayChannel == 1)
                    {
                        // 线下 支付宝免密 积分核销 暂不做处理
                    }
                    else
                    {
                        //当前积分规则列表
                        var bounusList = configSet.BonusLimitSettingConfigs.Where(x => x.CardTypeID == request.CardTypeID).ToList();
                        //积分抵扣金额
                        if (bounusList.Count > 0)
                        {
                            double.TryParse(rightID, out double rightIDValue);
                            //金额和积分进行筛选
                            var listItem = bounusList.FirstOrDefault(x => x.price == amount && x.socre == rightIDValue);
                            if (listItem == null)
                            {
                                result.Code = 2;
                                result.Message = "积分核销失败-1";
                                return result;
                            }
                            // 次数限制
                            var canUse = await CheckInfomation(configSet, order.MemberInfo.Mobile, order.PlateNo ?? order.Barcode);
                            if (!canUse)
                            {
                                result.Code = 2;
                                result.Message = "积分核销失败-车牌权益已达上限";
                                return result;
                            }
                        }
                        else
                        {
                            result.Code = 2;
                            result.Message = "积分核销失败-2";
                            return result;
                        }

                        // 核销积分
                        var bonusPostResponse = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                        {
                            MallID = order.MallID,
                            UserID = order.UID,
                            //Bonus = -order.Bonus,
                            Bonus = -double.Parse(rightID),
                            BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                            BonusTime = DateTime.Now,
                            Reason = "停车费扣减",
                            RefID = order.OrderTradeNo,
                            Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                            IsAsynchronous = true,
                        });

                        if (bonusPostResponse.Code != 1)
                        {
                            result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                            result.Message = "积分核销失败";
                            return result;
                        }
                        var logItem = new ParkBonusProLog(order.MallID, order.OrderTradeNo, order.ParkID, order.UID, order.OpenId, "", double.Parse(rightID));
                        logItem.Mobile = order.MemberInfo.Mobile;
                        logItem.PlateNo = order.PlateNo ?? order.Barcode;
                        await parkBonusProLogRepo.InsertAsync(logItem);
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
                //await WriteLog(result, order);
            }
            return result;
        }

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
                    var bonusRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        Bonus = double.Parse(rightModel.RightsID),
                        BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                        Reason = "积分退还",
                        RefID = order.OrderTradeNo,
                        RollBackRefID = string.Concat("rf_", request.OrderId),
                    });
                    if (bonusRes.Code == 1)
                    {
                        var startTime = DateTime.Now.Date;
                        var endTime = DateTime.Now.Date.AddDays(1);
                        await parkBonusProLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.OrderTradeNo == order.OrderTradeNo && u.Bonus == double.Parse(rightModel.RightsID) && u.CreateTime > startTime && u.CreateTime <= endTime);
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
                //await WriteLog(result, order);
            }
            return result;
        }
    
        protected async Task<bool> CheckInfomation(BonusLimitSetting set, string mobile, string plateNo)
        {
            var canUse = true;
            if (set.IsLimit)
            {
                // 查询当前用户手机号使用次数
                DateTime now = DateTime.Now;
                DateTime startTime = DateTime.Now;
                DateTime endTime = DateTime.Now;
                switch(set.LimitType)
                {
                    case 1:
                        startTime = DateTime.Now.Date;
                        endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                        break;
                    case 2:
                        int week = (int)now.DayOfWeek;
                        if (week == 0) week = 7; //周日
                        startTime = now.Date.AddDays(-(week - 1));
                        endTime = startTime.AddDays(7).AddSeconds(-1);
                        break;
                    case 3:
                        startTime = new DateTime(now.Year, now.Month, 1);
                        endTime = startTime.AddMonths(1).AddSeconds(-1);
                        break;
                }
                var countHasList = await parkBonusProLogRepo.GetListAsync(x => x.MallID == set.MallID && x.ParkID == set.ParkID && x.Mobile != mobile && x.PlateNo == plateNo && x.CreateTime >= startTime && x.CreateTime <= endTime, readPreference: ReadPreference.Primary);
                var countHas = countHasList.Select(x => x.Mobile).Distinct().Count();
                return set.LimitValue > countHas;
            }
            return canUse;
        }
    }
}
