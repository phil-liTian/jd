using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class WeChatSourceChannelCount : BaseWeChatStatisticsEntity<string>
    {
        public string MallName { get; set; }
        public long Count { get; set; }

        public SourceType Type { get; set; }

        public long DateType { get; set; }
    }
    public enum SourceType {
        [Description("直接关注公众号")]
        DirectAttention = 0,
        [Description("固定带参二维码")]
        QRCode = 1,
        [Description("周边摇一摇")]
        AroundShake = 5,
        [Description("一键上网")]
        OneClickInternet = 3,
        [Description("分享关注")]
        SharingAttention = 4,
        [Description("现金红包")]
        CashBonus =6,
        [Description("扫码积分")]
        AccumulatePoints = 2,

    }
}
