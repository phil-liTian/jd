using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.JoyCity
{
    public class CYDYCScoreChangePushRequest : RequestModel
    {
        public string mall_id { get; set; }
        public string cardNo { get; set; }
        public List<CYDYCScoreChangePushOpenIDItemModel> openid { get; set; }
        /// <summary>
        /// 1:消费+  2:补录+ 3:调整+- 4:抵现- 5:礼品兑换- 6:礼品退还+ 7:参加活动- 8:退货- 9:退抵现+ 10:过期- 11:注册赠送+ 12:签到赠送+ 13:活动赠送
        /// </summary>
        public string biz { get; set; }
        public string remark { get; set; }
        public string shopNo { get; set; }
        public string shopName { get; set; }
        public string score { get; set; }
        public string balanceScore { get; set; }
        public string date { get; set; }
    }

    public class CYDYCScoreChangePushOpenIDItemModel
    {
        public string id { get; set; }
        /// <summary>
        /// 1:支付宝 2:微信(服务号) 3:美团  4:小程序 5:其他  8:招商银行 
        /// </summary>
        public string type { get; set; }
        public string mall_id { get; set; }
    }

    public class CYDYCScoreChangePushResponse : JoyCityBaseResponseWithMsg
    {

    }
}