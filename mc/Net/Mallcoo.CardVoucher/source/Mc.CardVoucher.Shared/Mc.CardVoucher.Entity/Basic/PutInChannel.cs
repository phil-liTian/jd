using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 投放渠道实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PutInChannel : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 投放渠道ID
        /// </summary>
        public const string PICID = "PICID";

        #endregion

        /// <summary>
        /// 投放渠道ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 渠道编号
        /// </summary>
        public string ChannelNo { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 枚举渠道值
        /// </summary>
        public CouponChangeChannelV2 ChannelEnumValue { get; set; }

        /// <summary>
        /// 渠道类型
        /// </summary>
        public ChannelType ChannelType { get; set; }

        /// <summary>
        /// 商场ID集合【ChannelType == Custom 时此列有效】
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        #region 基础创建修改信息
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }
        #endregion
    }
}
