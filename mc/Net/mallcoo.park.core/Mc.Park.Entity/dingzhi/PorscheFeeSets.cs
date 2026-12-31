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
    /// 保时捷费用设置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PorscheFeeSets : IEntity<string>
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
        public List<PorscheFeeMapping> PorscheFeeMapping { get; set; }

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
    public class PorscheFeeMapping
    {
        /// <summary>
        /// 猫酷车场ID
        /// </summary>
        public long MCPID { get; set; }

        /// <summary>
        /// 猫酷车场Name
        /// </summary>
        public string MCPName { get; set; }

        /// <summary>
        ///  是否开启
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// 停车时长(分钟)
        /// </summary>
        public int ParkMunite{ get; set; }

        /// <summary>
        /// 停车时长对应金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        ///  是否开启首段时间
        /// </summary>
        public bool IsOpenFirst { get; set; }

        /// <summary>
        /// 首段停车时长(分钟)
        /// </summary>
        public int FirstMunite { get; set; }

        /// <summary>
        /// 首段停车时长对应金额
        /// </summary>
        public decimal FirstAmount { get; set; }
    }

}
