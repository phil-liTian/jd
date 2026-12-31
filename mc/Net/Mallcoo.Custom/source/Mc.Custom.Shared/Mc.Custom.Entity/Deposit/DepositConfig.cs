using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Deposit
{
    /// <summary>
    /// 储蓄卡配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DepositConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 用户咨询电话
        /// </summary>
        public int TelType { get; set; } = 1;

        /// <summary>
        /// 固话代码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 固话号码
        /// </summary>
        public string CodeNumber { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 注意事项
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// 储值卡卡样 图片
        /// </summary>
        public string CardImage { get; set; }

        /// <summary>
        /// 储值卡使用说明
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 储值卡开通协议
        /// </summary>
        public string Agreement { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

    }
}
