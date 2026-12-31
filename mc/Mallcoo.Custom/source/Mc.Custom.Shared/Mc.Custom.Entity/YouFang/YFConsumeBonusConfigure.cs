using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Enum.Common;
using Mc.Custom.Enum.YouFang;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YouFang
{
    /// <summary>
    /// 悠方定制消费积分规则
    /// </summary>
    public class YFConsumeBonusConfigure : LBaseMPEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public YFConsumeBonusConfigure()
        {
            CardConfigures = new List<MemberCardConfigure>();
            Commercials = new List<CommercialConfigure>();
            Shops = new List<ShopInfo>();
        }
        /// <summary>
        /// 规则编号
        /// </summary>
        public string Identifier { get; set; }
        /// <summary>
        /// 规则层级
        /// </summary>
        public ConfigureTypeEnum ConfigureType { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 生效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }
        /// <summary>
        /// 金额单位
        /// </summary>
        public decimal ConsumeUnit { get; set; }
        /// <summary>
        /// 积分单位
        /// </summary>
        public decimal BonusUnit { get; set; }
        /// <summary>
        /// 计算方式
        /// </summary>
        public ComputingModeEnum ComputingMode { get; set; }
        /// <summary>
        /// 会员卡集
        /// </summary>
        public List<MemberCardConfigure> CardConfigures { get; set; }
        /// <summary>
        /// 业态集
        /// </summary>
        public List<CommercialConfigure> Commercials { get; set; }
        /// <summary>
        /// 商户集
        /// </summary>
        public List<ShopInfo> Shops { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
    }
}
