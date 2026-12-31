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

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 芙蓉新天地
    /// </summary>
    [ParameterCheck(true)]
    public class FrDiscountService : BaseDiscountService, IDiscountService
    {
        public FrDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; } //= { 10566, 10565 };

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //result.Data.DisplayOrder = 4;

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            //需要的积分
            double needBonus = 0;
            //key:积分 value:金额
            Dictionary<string, double> dic = new Dictionary<string, double>();
            List<DZFRXTDBouns> bounusList = null;

            if ((!string.IsNullOrEmpty(request.RefID) || !string.IsNullOrEmpty(request.CardNo)) && request.Bonus > 0 && request.NeedPayAmount > 0)
            {
                string memberLevel = request.CardTitle;
                double needPayAmount = request.NeedPayAmount;
                double parkingMinutes = request.ParkingMinutes;
                double Bonus = request.Bonus;

                DateTime now = DateTime.Now;

                //当前积分规则列表
                bounusList = await dZFRXTDBounsRepo.GetBounusList(request.MallID, request.ParkID, memberLevel);

                IEnumerable<DZFRXTDBouns> list = null;

                List<ParkBonusRules> parkBonusRulesList = new List<ParkBonusRules>();
                List<double> bonusConvertTime = new List<double>();
                //积分抵扣金额
                if (bounusList.Count > 0)
                {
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
                    if (order.PayType == Park.Enum.PayType.AliNoSec && order.PayChannel == 1)
                    {
                        // 线下 支付宝免密 积分核销 暂不做处理
                    }
                    else
                    {
                        //当前积分规则列表
                        List<DZFRXTDBouns> bounusList = await dZFRXTDBounsRepo.GetBounusList(request.MallID, request.ParkID, order.MemberInfo.CardGrade);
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
                        parkBonusLogRepo.InsertAsync(new ParkBonusLog(order.MallID, order.ParkID, order.UID, order.OpenId, double.Parse(rightID)));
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
                //if (request.DeductStates == 2 || request.DeductStates == 0)
                //{
                //    result.Message = "积分核销状态不支持回滚";
                //    return result;
                //}

                order = await parkFeeOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                //if (order.NewVersion.HasValue && order.NewVersion.Value == 2)
                //{
                //    if (request.DeductStates == 2 || request.DeductStates == 0)
                //    {
                //        result.Message = "积分核销状态不支持回滚";
                //        return result;
                //    }
                //}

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
                        parkBonusLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.Bonus == double.Parse(rightModel.RightsID) && u.CreateTime > startTime && u.CreateTime <= endTime);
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
    }
}
