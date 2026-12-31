using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Entity.AliPay
{
    /// <summary>
    /// 支付宝付费会员卡模板
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliPayVipMemberCardConfig:IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡模板ID,非开发平台接口的卡模板ID
        /// </summary>
        public string TemplateID { get; set; }
        /// <summary>
        /// 卡模板名称
        /// </summary>
        public string CardName { get; set; }
        /// <summary>
        /// 会员卡类型
        /// </summary>
        public string CardType { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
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
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public AliPayVipMemberCardConfig()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
