using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.HostCore.StandardService;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.ThirdService
{
    public class FrDiscountFactory : BasicParkService
    {
        public async Task<GetStandardRightsResponse> GetFRXTDBouns(GetStandardRightsRequest request)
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
            Dictionary<string, int> dic = new Dictionary<string, int>();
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
                    list = bounusList.Where(x => x.price <= needPayAmount && x.socre <= Bonus).OrderByDescending(x=>x.price);
                    var tempMax = bounusList.Where(x => x.socre <= Bonus && x.price > needPayAmount).OrderBy(x => x.price).FirstOrDefault();
                    if(tempMax != null)
                    {
                        dic.Add(tempMax.socre.ToString(), tempMax.price);
                    }
                    foreach(var item in list)
                    {
                        dic.Add(item.socre.ToString(), item.price);
                    }
                }
            };
            result.Data.ShowType = 1;
            result.Data.IsShow = true;//展示

            foreach (KeyValuePair<string, int> item in dic)
            {
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = item.Key;
                m.Amount = item.Value;
                m.Minutes =  0;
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

        public async Task<DeductStandardRightsResponse> DeductFRXTDBouns(DeductStandardRightsRequest request)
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
                    if (order.PayType == Mall.Enum.PayType.AliNoSec && order.PayChannel == 1)
                    {
                        // 线下 支付宝免密 积分核销 暂不做处理
                    }
                    else
                    {
                        // 核销积分
                        var bonusPostResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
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
                        });

                        if (bonusPostResponse.Code != 1)
                        {
                            result.Code = Mc.CardVoucher.Enum.Code.Failure.GetValue();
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

        public async Task<RollbackStandardRightsResponse> RollbackFRXTDBouns(RollbackStandardRightsRequest request)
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
                    var bonusRes = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        Bonus = double.Parse(rightModel.RightsID),
                        BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu_Return,
                        BonusTime = DateTime.Now,
                        Reason = "积分退还",
                        RefID = string.Concat("rf_", request.OrderId)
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
