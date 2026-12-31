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
    /// 支付宝付费会员
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliPayVipMember : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 猫酷会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 支付宝商户签约时的pid
        /// </summary>
        public string MerchantPartnerID { get; set; }
        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string AliPayUserID { get; set; }
        /// <summary>
        /// 支付宝个人用户名称
        /// </summary>
        public string AliPayUserName { get; set; }
        /// <summary>
        /// 生日
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Sex { get; set; }
        /// <summary>
        /// 支付宝商圈会员卡号
        /// </summary>
        public string AliPayCardNo { get; set; }
        /// <summary>
        /// 卡模板ID
        /// </summary>
        public string TemplateID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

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
        public AliPayVipMember()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
