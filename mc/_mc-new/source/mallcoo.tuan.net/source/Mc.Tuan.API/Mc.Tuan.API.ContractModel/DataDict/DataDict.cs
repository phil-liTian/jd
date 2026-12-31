using Mc.Mall.Enum;
using System.Collections.Generic;

namespace Mc.Tuan.API.ContractModel.DataDict
{
    public static class DataDict
    {
        #region 支付方式
        /// <summary>
        /// 支付方式
        /// </summary>
        public static Dictionary<PayType, string> PayTypeDict = new Dictionary<PayType, string>()
        {
            {PayType.UnionPay, "银联在线支付"},
            {PayType.CinemaCard, "会员卡支付"},
            {PayType.AliPay, "支付宝客户端支付"},
            {PayType.WeixinPay,"微信开放平台"},
            {PayType.UnionPayControl,"银联控件支付"},
            {PayType.MpPay,"微信公众平台"},
            {PayType.AliPayWap,"支付宝支付"},
            {PayType.BaiDuWapPay,"百度支付"},
            {PayType.MemberPoint,"会员积分支付"},
            {PayType.HandOperate,"手动发送"},
            {PayType.UnionPayAllWay, "银联全渠道支付"},
        };
        #endregion
    }
}
