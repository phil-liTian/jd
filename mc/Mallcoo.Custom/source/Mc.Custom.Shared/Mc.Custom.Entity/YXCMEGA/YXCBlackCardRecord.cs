using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YXCMEGA
{
    /// <summary>
    /// 漕河泾 黑卡 活动- 参与 - 记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class YXCBlackCardRecord : LIDEntity
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [ExcelExportElement("ID", 1)]
        [BsonIgnore]
        public new long ID { get { return base.ID; } set { base.ID = value; } }
        /// <summary>
        /// 活动配置ID
        /// </summary>
        public long ConfigID { get; set; }
        /// <summary>
        /// 验证码(活动下唯一)
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 标签状态 成功：1   失败：0 
        /// </summary>
        public int MemberTagState { get; set; } = 0;
        public int CRMTagState { get; set; } = 0;

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        [ExcelExportElement("手机号", 2)]
        public string Mobile { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        [ExcelExportElement("会员卡号", 2)]
        public string CardNo { get; set; }
        /// <summary>
        /// 是否被使用
        /// </summary>
        [ExcelExportBoolean("是否被使用", 3)]
        public bool IsUse { get; set; }
        /// <summary>
        /// 领取时间-活动领取-打标签
        /// </summary>
        [ExcelExportElement("黑卡领取时间", 4)]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RewardTime { get; set; }
        /// <summary>
        /// des
        /// </summary>
        public string Salt1 { get; set; }

        /// <summary>
        ///记录创建时间 -- 二维码--导出人
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public virtual long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public virtual string Creator { get; set; }

    }
}
