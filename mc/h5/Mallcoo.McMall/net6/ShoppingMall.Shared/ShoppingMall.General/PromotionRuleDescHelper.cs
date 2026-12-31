using ShoppingMall.Entity;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General
{
    public static class PromotionRuleDescHelper
    {

        /// <summary>
        /// 积分抵现优惠规则
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static string PointsCashRuleDesc(PointsCashActivity item)
        {
            string desc = "";
            if (item.DiscountRate.HasValue && item.DiscountRate.Value < 100)
            {
                desc += $"全店按消费金额{(100 - item.DiscountRate) / 10}折优惠，";
            }
            if (item.SingleOrderMax.HasValue)
            {
                desc += $"单笔订单最高抵现{item.SingleOrderMax}元，";
            }
            if (item.SingleDayMax.HasValue)
            {
                desc += $"单日最高抵现{item.SingleDayMax}元，";
            }
            if (item.ActivityMax.HasValue)
            {
                desc += $"活动期间最高抵现{item.ActivityMax}元，";
            }
            if (item.DailyLimit.HasValue)
            {
                desc += $"单日最多抵现{item.DailyLimit}笔，";
            }

            if (item.ActivityLimit.HasValue)
            {
                desc += $"活动期间最多抵现{item.ActivityLimit}笔，";
            }

            if (item.OrderThreshold.HasValue)
            {
                desc += $"单笔订单满{item.OrderThreshold}元可参与，";
            }
            if (!string.IsNullOrWhiteSpace(desc))
            {
                desc = desc.TrimEnd('，');
            }
            if (item.OpenBudget)
            {
                desc += $"{(string.IsNullOrEmpty(desc) ? "" : "。")}{item.BudgetDesc}";
            }
            else if (!string.IsNullOrWhiteSpace(desc))
            {
                desc += "。";
            }
            //else
            //{
            //    desc += "；";
            //}
            return desc;
        }


        /// <summary>
        /// 获取满减描述
        /// </summary>
        /// <param name="discount"></param>
        /// <returns></returns>
        public static string MoneyOffRuleDesc(MoneyOffType moneyOffType, MoneyOffDiscount discount)
        {
            var str = new StringBuilder();

            foreach (var item in discount.DiscountRuleList)
            {
                if (!discount.IsCrossShop)
                {
                    str.Append("单店");
                }
                //循环满减并且时订单优惠
                if (discount.DiscountRuleType == Enum.DiscountRuleType.DiscountRate && item.DiscountType == Enum.DiscountType.DiscountAmount)
                {
                    str.Append("每");
                }
                str.Append("满");
                str.Append($"{(moneyOffType == MoneyOffType.FullQuantity ? (int)item.SatisfyAmount + "件" : item.SatisfyAmount + "元")}");
                if (item.DiscountType == Enum.DiscountType.DiscountAmount)
                {
                    str.Append($"减{item.Discount}元");

                    str.Append($"{(discount.DiscountRuleType == Enum.DiscountRuleType.DiscountRate && item.LimitAmount.HasValue ? $"（每单最多优惠{item.LimitAmount.Value}元）" : "")}");
                    str.Append(";");
                }
                else if (item.DiscountType == Enum.DiscountType.DiscountRate)
                {
                    str.Append($"打{item.Discount * 10}折");
                    str.Append(";");
                }
                else
                {
                    str.Clear();
                    str.Append("");
                }
                //str.Append((item.DiscountType == Enum.DiscountType.DiscountAmount ? $"{(discount.DiscountRuleType == Enum.DiscountRuleType.DiscountRate ? "每" : "")}满{(moneyOffType == MoneyOffType.FullQuantity ? (int)item.SatisfyAmount : item.SatisfyAmount)}{(moneyOffType == MoneyOffType.FullMoney ? "元" : moneyOffType == MoneyOffType.FullQuantity ? "件" : "")}减{item.Discount}元；" :
                //           item.DiscountType == Enum.DiscountType.DiscountRate ? $"满{(moneyOffType == MoneyOffType.FullQuantity ? (int)item.SatisfyAmount : item.SatisfyAmount)}{(moneyOffType == MoneyOffType.FullMoney ? "元" : moneyOffType == MoneyOffType.FullQuantity ? "件" : "")}打{item.Discount * 10}折；" : ""));
            }
            return str.ToString();
        }
    }
}
