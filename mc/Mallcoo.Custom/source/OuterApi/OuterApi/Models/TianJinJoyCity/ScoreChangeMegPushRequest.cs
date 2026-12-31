using System.Collections.Generic;

namespace OuterApi.Models.TianJinJoyCity
{
    /// <summary>
    /// 天津大悦城--积分变动消息推送Request
    /// </summary>
    public class ScoreChangeMegPushRequest : RequestModel
    {
        public string mall_id { get; set; }
        public string cardNo { get; set; }
        public List<OpenidModel> openid { get; set; }
        /// <summary>
        /// 1:消费+  2:补录+ 3:调整+- 4:抵现- 5:礼品兑换- 6:礼品退还+ 7:参加活动- 8:退货- 9:退抵现+ 10:过期- 11:注册赠送+ 12:签到赠送+ 13:活动赠送
        /// </summary>
        public string biz { get; set; }
        public string remark { get; set; }
        public string shopNo { get; set; }
        public string shopName { get; set; }
        /// <summary>
        /// 积分变动值
        /// </summary>
        public string score { get; set; }
        /// <summary>
        /// 最新余额
        /// </summary>
        public string balanceScore { get; set; }
        /// <summary>
        /// 积分变动时间
        /// </summary>
        public string date { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class OpenidModel
    {
        public string id { get; set; }
        /// <summary>
        /// 1:支付宝 2:微信(服务号) 3:美团  4:小程序 5:其他  8:招商银行
        /// </summary>
        public string type { get; set; }
        public string mall_id { get; set; }
    }

}