using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Discount.Service;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mc.Park.Entity.DZCommonRightSet;
using MallCoo.Framework.MongoDB;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 长沙金茂览秀城
    /// </summary>
    //[ParameterCheck(true)]
    public class JmlxcDiscountService : BaseDiscountService, IDiscountService
    {
        protected DZMemberRightUseInfoRepo dzMemberRightsUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        public JmlxcDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //result.Data.DisplayOrder = 4;

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc()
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

            var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
            if (rightsSet == null || rightsSet.TghConfigSet == null)
            {
                result.Code = 0;
                result.Message = "未配置优惠规则";
                return result;
            }
            var cardRule = rightsSet.JMLXCConfigSet.JMLXCCardRuleSetList.FirstOrDefault(x => x.CardGradeID == request.CardTypeID);
            if (cardRule == null)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            var cardScoreSetList = rightsSet.JMLXCConfigSet.JMLXCCardScoreSetList.Where(x => x.CardGradeID == request.CardTypeID).ToList();
            if (cardScoreSetList?.Count == 0)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }

            //key:积分 value:金额
            Dictionary<string, double> dic = new Dictionary<string, double>();
            bool bonusUpperLimit = false;//每日积分是否已达上限

            if ((!string.IsNullOrEmpty(request.RefID) || !string.IsNullOrEmpty(request.CardNo)) && request.Bonus > 0 && request.NeedPayAmount > 0)
            {
                double total = 0.0;
                if (cardRule.UsedBonusDailyLimit > 0)
                {
                    //查询当天使用数据，统计卡类型的积分总量
                    var usedList = await dzMemberRightsUseInfoRepo.JmlxcGetListByDate(request.MallID, DateTime.Now.Date, DateTime.Now.AddDays(1).Date, request.UID);
                    if (usedList?.Count > 0)
                    {
                        total = usedList.Sum(x => x.Right.MemberAmount);
                    }
                }
                //string memberLevel = request.CardTitle;
                double needPayAmount = request.NeedPayAmount;
                double bonus = request.Bonus;

                //金额和积分进行筛选
                IEnumerable<JMLXCCardScoreSet> list = cardScoreSetList.Where(x => x.Price < needPayAmount && x.Score <= bonus).OrderByDescending(x => x.Price);
                var tempMax = cardScoreSetList.Where(x => x.Score <= bonus && x.Price >= needPayAmount).OrderBy(x => x.Price).FirstOrDefault();
                if (tempMax != null)
                {
                    if (cardRule.UsedBonusDailyLimit > 0 && tempMax.Score + total > cardRule.UsedBonusDailyLimit)
                    {
                        bonusUpperLimit = true;
                    }
                    else
                    {
                        dic.Add(tempMax.Score.ToString(), tempMax.Price);
                    }
                }
                foreach (var item in list)
                {
                    if (cardRule.UsedBonusDailyLimit > 0 && item.Score + total > cardRule.UsedBonusDailyLimit)
                    {
                        bonusUpperLimit = true;
                        continue;
                    }
                    dic.Add(item.Score.ToString(), item.Price);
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
                if (bonusUpperLimit)
                    result.Data.ListTips = "当日积分优惠已达上限";
                else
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
                    try
                    {
                        var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                        if (rightsSet == null || rightsSet.TghConfigSet == null)
                        {
                            result.Code = 0;
                            result.Message = "未配置优惠规则";
                            return result;
                        }
                        var cardRule = rightsSet.JMLXCConfigSet.JMLXCCardRuleSetList.FirstOrDefault(x => x.CardGradeID == request.CardTypeID);
                        if (cardRule == null)
                        {
                            result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                            result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                            return result;
                        }
                        var cardScoreSetList = rightsSet.JMLXCConfigSet.JMLXCCardScoreSetList.Where(x => x.CardGradeID == request.CardTypeID).ToList();
                        if (cardScoreSetList?.Count == 0)
                        {
                            result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                            result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                            return result;
                        }
                        int.TryParse(rightID, out int rightIDValue);
                        var modelScore = cardScoreSetList.FirstOrDefault(x => x.Price == amount && x.Score == rightIDValue);
                        if (modelScore == null)
                        {
                            result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                            result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc() + "-3";
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = Code.CodeEnum.DayUseLimit.GetValue();
                        result.Message = ex.Message;
                        return result;
                    }
                    finally
                    {
                        try
                        {
                            if (result.Code != 1)
                            {
                                Mallcoo.Extensions.NLogFactory.Instance.Warn($"[JmlxcDiscountService]{result.Message}|{request.MallID}|{order.UID}");
                            }
                        }
                        catch { }
                    }


                    if (order.PayType == Park.Enum.PayType.AliNoSec && order.PayChannel == 1)
                    {
                        // 线下 支付宝免密 积分核销 暂不做处理
                    }
                    else
                    {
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

                        var memberRight = new DZMemberRightUseInfo(order.MallID, request.UID, request.Mobile, request.RefID, request.CardNo, order.PlateNo);
                        memberRight.Right.CardTypeID = request.CardTypeID;
                        memberRight.Right.MemberAmount = double.Parse(rightID);//存积分数
                        await dzMemberRightsUseInfoRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);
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

                        var usedInfo = await dzMemberRightsUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.UID == order.UID && x.CreateTime > DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date, sortExp: x => x.ID, sortType: SortType.Descending);
                        await dzMemberRightsUseInfoRepo.DeleteOneAsync(usedInfo.ID);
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
    }
}
/*
 项目：11230   长沙金茂览秀城

需求：可支持不同会员等级使用不同积分抵扣金额

1、银卡会员：

             50积分抵扣5元停车费，每日最多使用50积分；

2、金卡会员：

             50积分抵扣5元停车费，每日最多（累计）使用150积分；

验收标准
基于朝阳大悦城不同等级会员积分比例不同基础上 新增每日积分抵扣上限
     */

