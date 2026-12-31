using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service
{
    public static class DtoConvert
    {
        public static TuanDetailDto ConvertDto(this TuanOffer tuan)
        {
            if (tuan == null)
                return null;
            TuanDetailDto tDto = new TuanDetailDto();
            tDto.Id = tuan.ID;
            tDto.Name = tuan.Name;
            tDto.MarketPrice = tuan.MarketPrice;
            tDto.Price = tuan.Price;
            tDto.BigImage = tuan.BigImage;
            tDto.SmallImage = tuan.SmallImage;
            tDto.TotalSaled = tuan.Saled;
            //这边做一套逻辑，如果团购生效了，就加上预设人数，如果没有生效就显示实际的购买数量
            if (DateTime.Now >= tuan.BeginTime && DateTime.Now <= tuan.EndTime)
            {
                tDto.TotalSaled = tuan.PreSaled + tuan.Saled;
            }
            tDto.Type = (int)tuan.Type;
            tDto.Stock = tuan.Stock;
            tDto.BeginTime = Common.ConvertDateTimeInt(tuan.BeginTime);
            tDto.StrBeginTime = tuan.BeginTime.ToString("yyyy-MM-dd HH:mm:ss");
            tDto.EndTime = Common.ConvertDateTimeInt(tuan.EndTime);
            tDto.StrEndTime = tuan.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
            tDto.CanRefund = tuan.CanRefund;
            tDto.ExpireAutoRefund = tuan.ExpireAutoRefund;
            tDto.BuyLimit = tuan.BuyLimitParams.GeneralBuyLimit;
            tDto.Version = tuan.Version;
            tDto.BuyerMsgTip = tuan.BuyerMessageTip;
            tDto.BuyerMsgTitle = tuan.BuyerMessageTitle;
            tDto.BuyerMsgRequired = tuan.BuyerMessageRequired;
            tDto.BuyMinLimit = tuan.BuyMinLimit;
            //设置是否是付费会员专享
            tDto.PaidMembersOnly = tuan.PaidMembersOnly;
            tDto.CardTypes = new List<string>();

            if (tuan.NeedMallCard && tuan.MallCardTypes != null && tuan.MallCardTypes.Count > 0)
                tDto.CardTypes = tuan.MallCardTypes.Select(s => s.Name).ToList();

            if (tuan.NeedMallCard && tuan.PaidMembersOnly == false && tuan.PaidMemberCardLevels != null && tuan.PaidMemberCardLevels.Count > 0)
            {
                var paidMembersCardLevels = tuan.PaidMemberCardLevels.Select(s => s.Name).ToList();
                tDto.CardTypes.AddRange(paidMembersCardLevels);
            }

            tDto.IsHidePresetBuy = tuan.IsHidePresetBuy;
            tDto.GroupPrice = tuan.GroupPrice;
            tDto.ExpireSeconds = tuan.GroupExpire * 60;
            tDto.MinDeductAmount = Math.Round(Convert.ToDecimal(tuan.MinDeductAmount * 0.01), 2);
            tDto.MinDeductScore = tuan.MinDeductScore;
            tDto.IsAllowScoreDeduct = tuan.IsAllowScoreDeduct;
            tDto.MaxDeductAmount = tuan.MaxDeductAmount;
            tDto.MaxDeductScore = tuan.MaxDeductScore;
            tDto.GroupPeopleNumber = tuan.GroupPeopleNumber;
            tDto.GroupMasterPrice = tuan.GroupMasterPrice;
            tDto.GroupPayAmount = tuan.GroupPayAmount;
            tDto.GroupPayScore = tuan.GroupPayScore;
            tDto.TuanPayAmount = tuan.TuanPayAmount;
            tDto.TuanPayScore = tuan.TuanPayScore;
            tDto.IsAllowDynamicDeduct = tuan.IsAllowDynamicDeduct == true;
            tDto.GroupMasterPayAmount = tuan.GroupMasterPayAmount;
            tDto.GroupMasterPayScore = tuan.GroupMasterPayScore;
            tDto.IsCompatFullScore = tuan.IsAllowDynamicDeduct.HasValue;
            tDto.BuyLimitParams = new TuanDto.BuyLimitEntity();
            //限购参数
            if (tuan.BuyLimitParams != null)
            {
                tDto.BuyLimitParams.GeneralBuyLimit = tuan.BuyLimitParams.GeneralBuyLimit;
                tDto.BuyLimitParams.DayBuyLimit = tuan.BuyLimitParams.DayBuyLimit;
                tDto.BuyLimitParams.WeekBuyLimit = tuan.BuyLimitParams.WeekBuyLimit;
                tDto.BuyLimitParams.MonthBuyLimit = tuan.BuyLimitParams.MonthBuyLimit;
                tDto.BuyLimitParams.SingleBuyLimit=tuan.BuyLimitParams.SingleBuyLimit;
                if (tuan.BuyLimitParams.GeneralBuyLimit > 0 || tuan.BuyLimitParams.DayBuyLimit > 0 || tuan.BuyLimitParams.WeekBuyLimit > 0 || tuan.BuyLimitParams.MonthBuyLimit > 0 || tuan.BuyLimitParams.SingleBuyLimit>0)
                {
                    tDto.BuyLimitParams.IsOpenLimit = true;
                }
            }
            tDto.AllowShare = tuan.AllowShare.HasValue && tuan.AllowShare == true;
            tDto.EnableShareProfit = tuan.EnableShareProfit.HasValue && tuan.EnableShareProfit==true;


            tDto.MemberCardDiscountParams = new TuanDto.MemberCardDiscountEntity { 
            
            IsOpenMemberLevelDiscount=false,
            MallCardDiscount=new List<TuanDto.MallCardDiscountEntity>(),
            PaidMemberCardDiscount=new List<TuanDto.MallCardDiscountEntity>()
            };
            //会员优惠
            if (tuan.IsOpenMemberLevelDiscount)
            {
                tDto.MemberCardDiscountParams.IsOpenMemberLevelDiscount = true;

                if (tuan.MallCardDiscount != null && tuan.MallCardDiscount.Count > 0)
                {
                    foreach (var item in tuan.MallCardDiscount)
                    {
                        tDto.MemberCardDiscountParams.MallCardDiscount.Add(new TuanDto.MallCardDiscountEntity { 
                        
                            Id=item.Id,
                            PayAmount=item.PayAmount,
                            PayScore=item.PayScore,
                            Price=item.Price
                        });
                    }
                }


                if (tuan.PaidMemberCardDiscount != null && tuan.PaidMemberCardDiscount.Count > 0)
                {
                    foreach (var item in tuan.PaidMemberCardDiscount)
                    {
                        tDto.MemberCardDiscountParams.PaidMemberCardDiscount.Add(new TuanDto.MallCardDiscountEntity
                        {

                            Id = item.Id,
                            PayAmount = item.PayAmount,
                            PayScore = item.PayScore,
                            Price = item.Price
                        });
                    }
                }
            }
            return tDto;
        }
    }
}
