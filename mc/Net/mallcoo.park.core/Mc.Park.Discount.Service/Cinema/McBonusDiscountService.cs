using Mc.Cinema.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Park.Discount.Service;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 影院 积分权益
    /// </summary>
    //[ParameterCheck(false)]
    public class McBonusDiscountService : CinemaServiceBase, IDiscountService
    {
        public McBonusDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            if (request.BuyCount <= 0 || request.UID <= 0 || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var cinemaConfig = await cinemaConfigRepo.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.OpenStatus == Cinema.Enum.CinemaOpenStatus.Normal);
            if (cinemaConfig == null)
            {
                result.Code = CodeEnum.CinemaConfigNotExist.GetValue();
                result.Message = CodeEnum.CinemaConfigNotExist.GetDesc();
                return result;
            }
            if(cinemaConfig.BonusAllowance == null || cinemaConfig.BonusAllowance.Discount <= 0)
            {
                result.Code = CodeEnum.CinemaConfigNotExist.GetValue();
                result.Message = "积分优惠未配置";
                return result;
            }
            if (cinemaConfig.BonusAllowance.RemainPrize <= 0)
            {
                result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                result.Message = "积分优惠剩余预算不足";
                return result;
            }
            if(cinemaConfig.BonusAllowance.IsDeadline && cinemaConfig.BonusAllowance.StartTime.HasValue && cinemaConfig.BonusAllowance.EndTime.HasValue)
            {
                if(DateTime.Now< cinemaConfig.BonusAllowance.StartTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "积分优惠未开始";
                    return result;
                }
                if (DateTime.Now > cinemaConfig.BonusAllowance.EndTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "积分优惠已结束";
                    return result;
                }
            }
            Dictionary<string, double> dic = new Dictionary<string, double>();
            var dayOfBonusNum = 0;
            #region 积分权益
            if (cinemaConfig.CinemaPayType == 2)
            {
                result.Data.ShowType = 1;
                result.Data.IsShow = true;//展示
                result.Data.Checked = false;//展示
                bool isOut = false;
                var bonusAllowance = cinemaConfig.BonusAllowance;
                if (request.Bonus >= bonusAllowance.LeastBonus)
                {
                    if (bonusAllowance.Discount > (decimal)request.NeedPayAmount)
                        bonusAllowance.Discount = (decimal)request.NeedPayAmount;

                    //最大能用的积分数
                    var canUseMaxBonus = bonusAllowance.Discount * (bonusAllowance.BonusConvertRule / bonusAllowance.BonusConvertUnit) * request.BuyCount;
                    //层级
                    int level = (int)canUseMaxBonus % bonusAllowance.LeastBonus == 0 ? (int)canUseMaxBonus / bonusAllowance.LeastBonus : (int)canUseMaxBonus / bonusAllowance.LeastBonus + 1;
                    //该日积分使用数
                    //dayOfBonusNum = await bonusAllowanceUseInfoRepo.GetBonusNumber(request.MallID, cinemaConfig.ShopID, request.UID, DateTime.Now.ToString("yyyy-MM-dd"));
                    dayOfBonusNum = await bonusAllowanceUseInfoRepo.GetBonusNumber(request.MallID, cinemaConfig.ShopID, 0, DateTime.Now.ToString("yyyy-MM-dd"));

                    if (dayOfBonusNum < bonusAllowance.UseMaxBonusDaily)
                    {
                        for (int i = level; i >= 1; i--)
                        {
                            var bonus = bonusAllowance.LeastBonus * i;
                            var amount = bonusAllowance.LeastBonus * i / bonusAllowance.BonusConvertRule * (int)bonusAllowance.BonusConvertUnit;
                            isOut = bonus + dayOfBonusNum > bonusAllowance.UseMaxBonusDaily;
                            if (bonus > request.Bonus || isOut)
                            {
                                continue;
                            }
                            dic.Add(bonus.ToString(), amount);
                        }

                        foreach (KeyValuePair<string, double> item in dic)
                        {
                            RightsModel m = new RightsModel();
                            m.OrderRecord = request.OrderRecord;
                            m.RightsID = item.Key;
                            m.Amount = (int)item.Value;
                            m.Minutes = 0;
                            m.RightsType = 0;
                            if (m.RightsType == 0)
                            {
                                m.RightsName = string.Format("{0}积分抵扣{1}元", item.Key, (m.Amount / (double)100.0).ToString("0.##"));
                            }
                            else if (m.RightsType == 1)
                            {
                                m.RightsName = string.Format("{0}积分抵扣{1}", item.Key, Revert(m.Minutes));
                            }
                            if (result.Data.RightsList.Count == 0)
                            {
                                result.Data.ListTips = $"{item.Key}积分可用";
                            }
                            if (cinemaConfig.BonusAllowance.RemainPrize >= m.Amount)
                            {
                                result.Data.RightsList.Add(m);
                            }
                        }
                        if(result.Data.RightsList.Count < 1)
                        {
                            result.Data.IsShow = false;
                            result.Data.Status = false;
                            result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                            result.Message = "积分优惠剩余预算不足";
                            return result;
                        }
                        //if(result.Data.RightsList.Count > 0)
                        //{
                        //    var totalAmount = result.Data.RightsList.Sum(o => o.Amount);
                        //    if(cinemaConfig.BonusAllowance.RemainPrize < totalAmount)
                        //    {
                        //        result.Data.IsShow = false;
                        //        result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                        //        result.Message = "积分优惠剩余预算不足";
                        //        return result;
                        //    }
                        //}
                    }
                }
                if (result.Data.RightsList.Count > 0)
                {
                    result.Data.Status = true;
                }
                else
                {
                    result.Data.Status = false;
                    result.Data.ListTips = isOut || dayOfBonusNum >= bonusAllowance.UseMaxBonusDaily ? "已达到日积分使用上限" : "您的积分不足";
                }
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 核销积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            CinemaOrder order = null;
            try
            {
                order = await cinemaOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetValue();
                    result.Message = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetDesc();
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
                    var dayOfBonusNum = await bonusAllowanceUseInfoRepo.GetBonusNumber(order.MallID, order.ShopID, 0, DateTime.Now.ToString("yyyy-MM-dd"));
                    var cinemaConfig = await cinemaConfigRepo.GetAsync(x => x.MallID == order.MallID && x.ShopID == order.ShopID);
                    if (double.Parse(rightID) + dayOfBonusNum > cinemaConfig.BonusAllowance.UseMaxBonusDaily)
                    {
                        result.Code = 0;
                        result.Message = "已达到日积分使用上限";
                        return result;
                    }
                    //if (order.PayType == Mall.Enum.PayType.AliNoSec && order.PayChannel == 1)
                    if (false)
                    {
                        // 线下 支付宝免密 积分核销 暂不做处理
                    }
                    else
                    {
                        var isSuccess = await cinemaConfigRepo.ModifyBonusAllowance(mallID: order.MallID, shopID: order.ShopID, amount: -(long)amount);
                        if (!isSuccess)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "积分优惠剩余预算不足";
                            return result;
                        }

                        await Insert_Budget(mallid: order.MallID, shopid: order.ShopID, cinemaID: order.CinemaID, useType: 1,
                                            adjustmentAmount: -(long)amount, creatorID: 0, creator: "useBonus");

                        // 核销积分
                        var bonusPostResponse = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                        {
                            MallID = order.MallID,
                            UserID = order.UID,
                            Bonus = -double.Parse(rightID),
                            BonusAction = ClientUser.Enum.BonusAction.MovieTicket_Redu,
                            BonusTime = DateTime.Now,
                            Reason = "电影票扣减",
                            RefID = string.Concat("rf_", order.OrderTradeNo),
                            Other = "{\"QMMTradeNo\":\"" + order.QMMTradeNo + "\"}",
                            IsAsynchronous = true,
                        });

                        if (bonusPostResponse.Code != 1)
                        {
                            await cinemaConfigRepo.ModifyBonusAllowance(mallID: order.MallID, shopID: order.ShopID, amount: (long)amount);
                            result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                            result.Message = "积分核销失败";
                            return result;
                        }
                        await bonusAllowanceUseInfoRepo.InsertAsync(new BonusAllowanceUseInfo(order.MallID, order.ShopID, order.UID, order.Mobile, int.Parse(rightID), (decimal)amount));
                        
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
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 回滚积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            CinemaOrder order = null;
            try
            {
                if (request.DeductStates == 2)
                {
                    result.Message = "积分超时核销状态的不回滚";
                    return result;
                }

                order = await cinemaOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    var bonusRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                    {
                        MallID = order.MallID,
                        UserID = order.UID,
                        Bonus = double.Parse(rightModel.RightsID),
                        BonusAction = ClientUser.Enum.BonusAction.MovieTicket_Redu_Return,
                        BonusTime = DateTime.Now,
                        Reason = "电影票积分回滚",
                        RefID = order.OrderTradeNo,
                        Other = "{\"QMMTradeNo\":\"" + order.QMMTradeNo + "\"}",
                        IsAsynchronous = true,
                    });

                    //{
                    //    MallID = order.MallID,
                    //    UID = order.UID,
                    //    BonusAction = ClientUser.Enum.BonusAction.MovieTicket_Redu_Return,
                    //    TradeSerialNo = order.OrderTradeNo,
                    //});
                    if (bonusRes.Code != 1)
                    {
                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = "积分回滚失败";
                        return result;
                    }

                    await bonusAllowanceUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.ShopID == order.ShopID && u.Bonus == double.Parse(rightModel.RightsID));
                    await cinemaConfigRepo.ModifyBonusAllowance(mallID: order.MallID, shopID: order.ShopID, amount: (long)rightModel.Amount);
                    await Insert_Budget(mallid: order.MallID, shopid: order.ShopID, cinemaID: order.CinemaID, useType: 1,
                                            adjustmentAmount: (long)rightModel.Amount, creatorID: 0, creator: "useBonus");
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