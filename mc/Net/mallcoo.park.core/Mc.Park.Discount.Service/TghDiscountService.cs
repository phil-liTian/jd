using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Park.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.MVip.Contract.Param;
using Mc.MallCardHelper;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 太古汇 定制消费优惠
    /// </summary>
    [ParameterCheck(false)]
    public class TghDiscountService : BaseDiscountService, IDiscountService
    {
        private DZCommonRightSetRepo dzCommonRightSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();

        public TghDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc()
                 || request.CardTitle == Code.CodeEnum.Exception.GetDesc()
                )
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

            //var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            //if (park == null)
            //{
            //    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
            //    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
            //    return result;
            //}

            var rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == request.MallID);
            if (rightsSet == null || rightsSet.TghConfigSet == null)
            {
                result.Code = 0;
                result.Message = "未配置优惠规则";
                return result;
            }
            var cards = rightsSet.TghConfigSet.TghCardSetList.Where(x => x.CardGradeTitle == request.CardTitle).ToList();
            if (cards == null || cards.Count == 0)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            //DateTime startTime = now.Date.AddHours(rightsSet.TghConfigSet.DayOfTime);
            //DateTime endTime = now.Date.AddDays(1).AddHours(rightsSet.TghConfigSet.DayOfTime);
            //if (!(now >= startTime && now <= endTime))
            //{
            //    result.Code = 0;
            //    result.Message = "不在有效时间内";
            //    return result;
            //}
            var extend = JObject.Parse(request.ExtendFields);
            var dayOfTime = rightsSet.TghConfigSet.DayOfTime;
            DateTime startTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddHours(dayOfTime) : DateTime.Now.Date.AddDays(-1).AddHours(dayOfTime);
            DateTime endTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddDays(1).AddHours(dayOfTime) : DateTime.Now.Date.AddHours(dayOfTime);
            var used = await dzDiscountUseInfoRepo.CheckUsedToday(request.MallID, request.UID, (string)extend["PlateNo"], startTime, endTime);
            if (used)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "您已享受过优惠了";
                result.Data.RightsList.Add(new RightsModel());
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                return result;
            }

            var card = CheckTags(request.MallID, request.RefID, cards);
            if (card == null)
            {
                result.Code = 0;
                result.Message = "会员标签不匹配";
                return result;
            }
            if (!CheckConsumptions(request.MallID, request.RefID, card.ShopConsumptionCount, rightsSet.TghConfigSet.DayOfTime))
            {
                result.Code = 0;
                result.Message = "消费门槛未达到";
                return result;
            }
            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.RightsList = new List<RightsModel>();
            RightsModel rightsModel = new RightsModel();
            rightsModel.OrderRecord = request.OrderRecord;
            rightsModel.RightsID = Guid.NewGuid().ToString("N");
            rightsModel.RightsType = 0;
            if (request.ParkingMinutes < card.DiscountTimeHours * 60)
            {
                rightsModel.Amount = (int)request.NeedPayAmount - card.DiscountedAmount;
                rightsModel.RightsName = string.Format("前{0}小时停车费优惠至{1}元", card.DiscountTimeHours, (card.DiscountedAmount / (double)100.0).ToString("0.##"));
            }
            else
            {
                rightsModel.Amount = card.DiscountTimeHours * 1600 - card.DiscountedAmount;
                rightsModel.RightsName = string.Format("前{0}小时停车费优惠至{1}元", card.DiscountTimeHours, (card.DiscountedAmount / (double)100.0).ToString("0.##"));
            }
            result.Data.RightsList.Add(rightsModel);
            result.Data.Checked = true;
            return result;
        }

        /// <summary>
        /// 核销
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
                if(!string.IsNullOrWhiteSpace(rightID) && amount == 0)
                {
                    result.Code = 1;
                    return result;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    var rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (rightsSet == null || rightsSet.TghConfigSet == null)
                    {
                        result.Code = 0;
                        result.Message = "未配置优惠规则";
                        return result;
                    }
                    var dayOfTime = rightsSet.TghConfigSet.DayOfTime;
                    DateTime startTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddHours(dayOfTime) : DateTime.Now.Date.AddDays(-1).AddHours(dayOfTime);
                    DateTime endTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddDays(1).AddHours(dayOfTime) : DateTime.Now.Date.AddHours(dayOfTime);
                    var used = await dzDiscountUseInfoRepo.CheckUsedToday(request.MallID, request.UID, order.PlateNo, startTime, endTime);
                    if (used)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }

                    DZDiscountUseInfo dzDiscountUseInfo = new DZDiscountUseInfo();
                    dzDiscountUseInfo.MallID = order.MallID;
                    dzDiscountUseInfo.ParkID = order.ParkID;
                    dzDiscountUseInfo.PlateNo = !string.IsNullOrEmpty(order.PlateNo) ? order.PlateNo : order.Barcode;
                    dzDiscountUseInfo.OrderID = order.ID;
                    dzDiscountUseInfo.UID = order.UID;
                    dzDiscountUseInfo.OrderRecord = request.OrderRecord;
                    dzDiscountUseInfo.Identify = rightID;
                    dzDiscountUseInfo.Amount = (int)amount;
                    dzDiscountUseInfo.Minutes = minutes;
                    await dzDiscountUseInfoRepo.InsertAsync(dzDiscountUseInfo);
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
        /// 回滚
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
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && rightModel.Amount == 0)
                {
                    result.Code = 1;
                    return result;
                }
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    await dzDiscountUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.Identify == rightModel.RightsID);
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        private DZCommonRightSet.TghCardSet CheckTags(long mallID, string cardID, List<DZCommonRightSet.TghCardSet> cards)
        {
            //mallID = 11132;
            //cardID = "366161642058158080";
            List<string> memberTags = new List<string>();
            if (cards?.Count > 0)
            {
                DZCommonRightSet.TghCardSet card = null;
                var memberTagsRes = MallCardOutSideHelper.AnyMallCard(new AnyParam()
                {
                    Method = "MemberTagName",
                    Args = new List<string>() { cardID },
                    MallID = mallID
                });
                if (memberTagsRes.Code == 1 && !string.IsNullOrEmpty(memberTagsRes.Data))
                {
                    try
                    {
                        var contentJO = JObject.Parse(memberTagsRes.Data);
                        JArray contentJA = (JArray)contentJO["data"];
                        foreach (var item in contentJA)
                        {
                            memberTags.Add((string)item["tagName"]);
                        }
                    }
                    catch (Exception e)
                    {
                    }
                }
                if (memberTags.Count > 0)
                {
                    card = cards.FirstOrDefault(x => memberTags.Contains(x.MemberTags));
                }
                if (card == null)
                {
                    card = cards.FirstOrDefault(x => string.IsNullOrEmpty(x.MemberTags));
                }
                return card;
            }
            return null;
        }

        private bool CheckConsumptions(long mallID, string cardID, int consumptionCount, int dayOfTime)
        {
            //mallID = 11132;
            //cardID = "366161642058158080";
            if (consumptionCount > 0)
            {
                int count = 0;

                DateTime startTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddHours(dayOfTime) : DateTime.Now.Date.AddDays(-1).AddHours(dayOfTime);
                DateTime endTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddDays(1).AddHours(dayOfTime) : DateTime.Now.Date.AddHours(dayOfTime);
                var bonusList = MallCardOutSideHelper.QueryBonusList(new GetBonusListParam
                {
                    MallID = mallID,
                    StartTime = startTime,
                    EndTime = endTime,
                    PageIndex = 1,
                    PageSize = 3000,
                    QueryType = MVip.Code.Enum.QueryType.CardNo,
                    Query = cardID
                });
                if (bonusList.Code == 1 && bonusList.Data != null && bonusList.Data.Details?.Count > 0)
                {
                    try
                    {
                        var data = bonusList.Data.Details;
                        var consumtions = data.Where(x => (x.Other == "makeup" || x.Other == "积分补录" || x.Other == "cosumadd" || x.Other == "消费获取") && !string.IsNullOrEmpty(x.ShopName));

                        var ls2 = from ps in consumtions
                                  group ps by new { ps.ShopName }
                                  into g
                                  select new
                                  {
                                      Name = g.Key,
                                      //Count = g.Count(),
                                  };
                        count = ls2.Count();
                    }
                    catch (Exception e)
                    {

                    }
                }
                return count >= consumptionCount;
            }
            return true;
        }
    }
}
//每人每天享受一次，
//会员才能享用，与积分和券优惠互斥

