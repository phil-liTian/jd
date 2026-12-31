using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Entity.YunShanFu
{
    /// <summary>
    /// 卡券信息实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardVoucherInfo : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 卡券ID
        /// </summary>
        public const string CVIID = "CVIID";

        #endregion

        /// <summary>
        /// 卡券ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 卡券模板ID（券模块的模板ID）
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户RefID，用于与云闪付交互（此处为手机号）
        /// </summary>
        public string UserRefID { get; set; }

        #region 核销相关信息

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        #endregion

        /// <summary>
        /// 启用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 验证码（云闪付券交易流水号transSeqId）
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 云闪付券内部券码
        /// </summary>
        public string CouponCd { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        [BsonElement("PICMID")]
        public long PutInCouponManageID { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 核销方版本ID
        /// </summary>
        public long VerifiRuleVersionID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CardVoucherInfo()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
