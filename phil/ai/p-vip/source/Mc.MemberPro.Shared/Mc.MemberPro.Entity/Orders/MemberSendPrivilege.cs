using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity.Orders
{
    /// <summary>
    /// 会员发放权益表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberSendPrivilege : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 标识ID（IMS：RequestID）
        /// </summary>
        public string IdentityID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 退款单号（OrderRefund.ID），退款后有值
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 业务类别
        /// </summary>
        public BusinessType BusinessType { get; set; }

        /// <summary>
        /// 营销资源类型
        /// </summary>
        public PrivilegeResourceType ResourceType { get; set; }

        /// <summary>
        /// 营销资源内容描述
        /// </summary>
        public string ResourceContent { get; set; }

        /// <summary>
        /// 第三方ID1（IMS：营销规则ID）
        /// </summary>
        public string ThirdPartyID1 { get; set; }

        /// <summary>
        /// 第三方名称1（IMS：营销规则名称）
        /// </summary>
        public string ThirdPartyName1 { get; set; }

        /// <summary>
        /// 第三方ID2（券：券模板ID）
        /// </summary>
        public string ThirdPartyID2 { get; set; }

        /// <summary>
        /// 第三方ID3（券：三级渠道ID（BusinessID））
        /// </summary>
        public string ThirdPartyID3 { get; set; }

        /// <summary>
        /// 第三方ID4（券：四级渠道ID（TraceID））
        /// </summary>
        public string ThirdPartyID4 { get; set; }

        /// <summary>
        /// 券码【券专用】
        /// </summary>
        public string CouponVCode { get; set; }

        /// <summary>
        /// 奖励数量（券：1，积分：积分数）
        /// </summary>
        public double Quantity { get; set; }

        /// <summary>
        /// 退还的奖励数量（券：1，积分：积分数）【已作废时此列有值】
        /// </summary>
        public double BackQuantity { get; set; }

        /// <summary>
        /// 是否已作废（true：已作废，false：未作废）
        /// </summary>
        public bool IsInvalid { get; set; }

        /// <summary>
        /// 发放时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendTime { get; set; }

        #region Other
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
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
        #endregion
    }
}
