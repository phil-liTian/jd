using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{

    /// <summary>
    /// 企业微信配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class EnterpriseConfig : Extend, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        ///渠道，微信传1
        /// </summary>
        public EnterpriseChannel Channel { get; set; }

        /// <summary>
        ///主标题
        /// </summary>
        public string MainTitle { get; set; }

        /// <summary>
        ///副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 允许展示页面
        /// </summary>
        public List<int> AllowShowPages { get; set; }

        /// <summary>
        ///企微二维码配置Id
        /// </summary>
        public long BusinessConfigId  { get; set; }
        /// <summary>
        /// 业务编码
        /// </summary>
        public int BusinessCode { get; set; }
        /// <summary>
        ///有效期类型
        /// </summary>
        public PeriodType PeriodType { get; set; }

        /// <summary>
        /// 展示开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ShowBeginTime { get; set; }
        /// <summary>
        /// 展示结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ShowEndTime { get; set; }
        /// <summary>
        /// 商品参与类型
        /// </summary>
        public GoodsJoinType Type { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
    }
}
