using Mc.Mall.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General
{
    /// <summary>
    /// 支付方式 帮助类
    /// </summary>
    public class PayTypeHelper
    {

        #region 将内部支付方式 转换为 对应的 外部支付方式集合
        /// <summary>
        /// 将内部支付方式 转换为 对应的 外部支付方式集合
        /// </summary>
        /// <param name="ownPayType"></param>
        /// <returns></returns>
        public static List<PayType> GetListByOwnPayType(OwnPayType ownPayType)
        {
            if(ownPayType <= 0)
            {
                return null;
            }
            List<PayType> payTypeList = new List<PayType>();
            #region 根据内部支付方式，获取其对应的猫酷支付方式
            switch (ownPayType)
            {
                case OwnPayType.AliPay: //支付宝支付
                    payTypeList = GetListByAliPay();
                    break;
                case OwnPayType.WeChatPay:  //微信支付
                    payTypeList = GetListByWeChatPay();
                    break;
                case OwnPayType.UnionPayAllWay:   //银联全渠道支付
                    payTypeList.Add(PayType.UnionPayAllWay);
                    break;
                case OwnPayType.PaPay:  //平安付
                    payTypeList.Add(PayType.PaPay);
                    break;
                case OwnPayType.MemberPoint:    //会员积分支付
                    payTypeList.Add(PayType.MemberPoint);
                    break;
                case OwnPayType.MoneyAndPoint:  //钱+积分混合支付
                    //第一种支付方式为任意一种
                    payTypeList.Add((PayType)9999);
                    //第二种支付方式为 积分支付
                    payTypeList.Add(PayType.MemberPoint);
                    break;
                case OwnPayType.WxPayNew:
                    payTypeList.Add(PayType.WxPayNew);
                    break;
                case OwnPayType.XinHeValueCard:
                    payTypeList.Add(PayType.XinHeValueCard);
                    break;
                case OwnPayType.TiktokPay:
                    payTypeList.Add(PayType.TiktokPay);
                    break;
                case OwnPayType.Injoyminwallet:
                    payTypeList.Add(PayType.Injoyminwallet);
                    break;
            }
            #endregion

            return payTypeList;
        }

        /// <summary>
        /// 内部支付宝支付 对应 外部PayType（具体支付方式）
        /// </summary>
        /// <returns></returns>
        private static List<PayType> GetListByAliPay()
        {
            List<PayType> payTypeList = new List<PayType>();
            payTypeList.Add(PayType.AliPay);
            payTypeList.Add(PayType.AliPayWap);
            payTypeList.Add(PayType.AliAppPay);
            payTypeList.Add(PayType.AliWapPay);
            payTypeList.Add(PayType.AliNoSec);
            payTypeList.Add(PayType.AliJsPay);

            return payTypeList;
        }

        /// <summary>
        /// 内部微信支付 对应 外部PayType（具体支付方式）
        /// </summary>
        /// <returns></returns>
        private static List<PayType> GetListByWeChatPay()
        {
            List<PayType> payTypeList = new List<PayType>();
            payTypeList.Add(PayType.MpPay);
            payTypeList.Add(PayType.WeixinPay);
            payTypeList.Add(PayType.WftWx);
            payTypeList.Add(PayType.WxNoSec);
            payTypeList.Add(PayType.WxMin);

            return payTypeList;
        }
        #endregion
    }
}
