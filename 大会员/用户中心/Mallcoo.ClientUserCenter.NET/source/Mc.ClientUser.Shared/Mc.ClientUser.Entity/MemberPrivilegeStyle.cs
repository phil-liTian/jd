using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 会员权益 - C端页面装修样式
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPrivilegeStyle : IAutoIncr<long>
    {
        public MemberPrivilegeStyle()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            BizStatus = Status.Normal;
        }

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
        /// 风格类型
        /// </summary>
        public int StyleType { get; set; }

        /// <summary>
        /// 是否激活
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// 样式图片链接地址
        /// </summary>
        public string StyleImageUrl { get; set; }

        /// <summary>
        /// 背景图片链接地址
        /// </summary>
        public string BgImageUrl { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public string BgColor { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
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
        /// <summary>
        /// 状态
        /// </summary>
        public Status BizStatus { get; set; }
    }
}
