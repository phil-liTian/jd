using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Service.DICT
{
    public static class OffLineExt
    {
        /// <summary>
        /// 交易类型1.银行卡 2.现金 3.扫码支付（收款码）4.扫码支付（扫一扫）
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static string GetPayType(int payType)
        {
            switch (payType)
            {
                case 1:
                    return "银行卡";
                case 2:
                    return "现金";
                case 3:
                    return "扫码支付（收款码）";
                case 4:
                    return "扫码支付（扫一扫）";
            }
            return "未知";
        }
        /// <summary>
        /// 支付渠道1.支付宝 2.微信支付 3.拉卡拉钱包 4.百度钱包 5.京东钱包 6.银联钱包 7.会员付 8.预付卡
        /// </summary>
        /// <param name="payMethod"></param>
        /// <returns></returns>
        public static string GetPayMethod(int payMethod)
        {
            switch (payMethod)
            {
                case 1:
                    return "支付宝";
                case 2:
                    return "微信支付";
                case 3:
                    return "拉卡拉钱包";
                case 4:
                    return "百度钱包";
                case 5:
                    return "京东钱包";
                case 6:
                    return "银联钱包";
                case 7:
                    return "会员付";
                case 8:
                    return "预付卡";
            }
            return "未知";
        }

        public static string GetRefundStatus(int status)
        {
            switch (status)
            {
                case 1:
                    return "待退款";
                case 2:
                    return "已退款";
                case 3:
                    return "已取消";
            }
            return "未知";
        }

        public static string GetRefundType(int type)
        {
            switch (type)
            {
                case 1:
                    return "原路退回";
                case 2:
                    return "现金";
            }
            return "未知";
        }
    }
}
