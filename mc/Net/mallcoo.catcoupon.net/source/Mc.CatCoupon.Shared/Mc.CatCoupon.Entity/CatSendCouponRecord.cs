using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 发券记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CatSendCouponRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 主动发券ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 发券规则表ID(CatSendCoupon)
        /// </summary>
        public long CatSendID { get; set; }

        /// <summary>
        /// 冻结表ID
        /// </summary>
        public long FreezeID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发券组合
        /// </summary>
        public string SendCouponGroup { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        [BsonElement("CVRID")]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券规则编号
        /// </summary>
        public string CardVoucherRuleNO { get; set; }
        /// <summary>
        /// 卡券规则名称
        /// </summary>
        public string CardVoucherRuleName { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 发券方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 发券方名称
        /// </summary>
        public string VerificationName { get; set; }

        /// <summary>
        /// 发券方式
        /// </summary>
        public CatSendCouponType SendCouponType { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string UserPhone { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string UserCard { get; set; }

        /// <summary>
        /// 发放时间(长效二维码冻结时间，临时二维码扫码调接口时间，指定用户是发券时间)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 发放人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 发放人Name
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 发券结果
        /// </summary>
        public string SendResult { get; set; }

        /// <summary>
        /// 发券结果ID 1：成功  2：待领取  3：放弃发券  4：重复领取  5：库存不足 6：服务器错误
        /// </summary>
        public int SendResultID { get; set; }

        /// <summary>
        /// 标识
        /// </summary>
        public string GUID { get; set; }

        /// <summary>
        /// 调用接口Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 调用接口Mes
        /// </summary>
        public string Msg { get; set; }
        /// <summary>
        /// 发放备注
        /// </summary>
        public string SendRemark { get; set; }
    }
}
