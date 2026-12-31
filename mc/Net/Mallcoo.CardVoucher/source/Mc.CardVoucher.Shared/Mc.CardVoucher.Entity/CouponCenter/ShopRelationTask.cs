using MongoDB.Bson;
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
    /// 商户与业务绑定关系变更表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopRelationTask : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CVRNo { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 第三方ID（投放时传入的一级渠道ID）【删除投放时无值】
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 对应的商户ID集合【删除投放时无值】
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 渠道ID（投放时传入的PutInChannelID）
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 操作类型（1：删除，2：修改）
        /// </summary>
        public int OperateType { get; set; }

        /// <summary>
        /// 1：待执行，2：执行成功，3：执行失败
        /// </summary>
        public int TaskStatus { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
