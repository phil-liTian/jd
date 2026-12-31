using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Raven.Data.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 兑换码表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RedeemCode : BaseMallEntity
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 发放人
        /// </summary>
        public string Releaser { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EnableTime { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SkuID { get; set; }
        
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
        
        /// <summary>
        /// 兑换码生成状态枚举
        /// </summary>
        public CreateDetailStatus CreateDetailStatus { get; set; }
        

        public RedeemCode()
        {
            CreateDetailStatus = CreateDetailStatus.NotStart;
            EnableTime = DateTime.Now;
        }
    }
}
