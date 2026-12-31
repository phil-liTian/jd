using Mc.CouponCenter.Enum;
using Mc.Mall.Enum;
using Mc.Tuan.AllClientService;
using Mc.Tuan.AllClientService.Entity.Pay;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.MP.Business
{
    public static class DataDict
    {
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "启用"},
            {Status.Freezed,"禁用"},
            {Status.Deleted,"删除"}
        };

        /// <summary>
        /// 卡券类型字典
        /// </summary>
        public readonly static Dictionary<CardVoucherType, string> CardVoucherTypeDict = new Dictionary<CardVoucherType, string>()
        {
            {CardVoucherType.None, ""},
            {CardVoucherType.Vouchers,"代金券"},
            {CardVoucherType.DiscountCoupon,"折扣券"},
            {CardVoucherType.ExchangeVoucher,"兑换券"},
            {CardVoucherType.Coupon,"优惠券"},
            {CardVoucherType.ParkingTicket,"停车券"},
            {CardVoucherType.BuyCoupons,"团购券"},
        };

        /// <summary>
        /// 团购类型字典
        /// </summary>
        public readonly static Dictionary<TuanType, string> TuanTypeDict = new Dictionary<TuanType, string>()
        {
            {TuanType.Common, "团购"},
            {TuanType.Group,"拼团"},
            { TuanType.Flash, "秒杀！"},
        };

        /// <summary>
        /// 支付渠道信息字典
        /// </summary>
        /// <returns></returns>
        public static List<SupportPayChannelModel> PayChannelInfoDict()
        {
            List<SupportPayChannelModel> channelInfoList = new List<SupportPayChannelModel>();
            try
            {
                //获取支付渠道信息列表
                channelInfoList = PayService.GetPayChannelSupportList();
            }
            catch
            { }
            return channelInfoList;
        }
    }
}
