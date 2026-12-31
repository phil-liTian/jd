using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity.dingzhi
{
    /// <summary>
    /// 保时捷基础设置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PorscheBaseSets : IEntity<string>
    {
        /// <summary>
        /// 唯一码
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///  车场对应关系
        /// </summary>
        public List<PBParkMapping> PBParkMapping { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }

    /// <summary>
    /// 保时捷车场对应关系
    /// </summary>
    public class PBParkMapping
    {
        /// <summary>
        /// 猫酷车场ID
        /// </summary>
        public long MCPID { get; set; }

        /// <summary>
        /// 猫酷车场名称
        /// </summary>
        public string MCPName { get; set; }

        // <summary>
        /// 猫酷车场地址
        /// </summary>
        public string MCAddress { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string city { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string district { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string latitude { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public string longtitude { get; set; }
        /// <summary>
        /// 开放开始时间 hhmmss格式
        /// </summary>
        public string openTime { get; set; }
        /// <summary>
        /// 开放结束时间 hhmmss格式
        /// </summary>
        public string closeTime { get; set; }
        /// <summary>
        /// 是否支持在线支付 1.是 0.否
        /// </summary>
        public int onlinePay { get; set; }
        /// <summary>
        /// 一天封顶计费价格
        /// </summary>
        public string maxFeePerDay { get; set; }
        /// <summary>
        /// 特殊计费规则,当区间计费字段(日间,夜间一小时内外计费价格)都为空时,特殊计费规则为必填
        /// </summary>
        public string otherFee { get; set; }
        /// <summary>
        /// 进场免费时长 单位(分钟)
        /// </summary>
        public int entranceFreeTime { get; set; }
        /// <summary>
        /// 线下车场ID
        /// </summary>
        public string ThirdParkId { get; set; }
    }
}
