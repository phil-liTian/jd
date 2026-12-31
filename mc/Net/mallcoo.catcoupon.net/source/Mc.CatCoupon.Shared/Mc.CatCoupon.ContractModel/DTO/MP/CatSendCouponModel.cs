using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ContractModel.DTO.MP
{
    /// <summary>
    /// 猫管家多券新增
    /// </summary>
    public class CatSendCouponModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发放商场用户集合
        /// </summary>
        public List<JoinMallUser> JoinMallUserIDList { get; set; }

        /// <summary>
        /// 属性类型（选择商家时显示  默认代发）
        /// </summary>
        public AttributeType AttributeType { get; set; }

        /// <summary>
        /// 发券方（2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 参与商家
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }

        /// <summary>
        /// 选择券集合
        /// </summary>
        public List<OptCoupon> OptCouponList { get; set; }

        /// <summary>
        /// 开启券领取限制
        /// </summary>
        public bool IsOpenCouponReceiveLimit { get; set; }
        /// <summary>
        /// 卡券领取限制
        /// </summary>
        public CouponReceiveLimitEntity CouponReceiveLimit { get; set; }

    }

    /// <summary>
    /// 选择券信息
    /// </summary>
    public class OptCoupon
    {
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
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }
        
        /// <summary>
        /// 每人最多领取数量（输入数字正整数）
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 每人每天最多领取数量（输入数字正整数）
        /// </summary>
        public int EPEDMaxGet { get; set; }

        /// <summary>
        /// 每日最多发放数量（输入数字正整数，为null或0表示不限制）
        /// </summary>
        public int? EDMaxSend { get; set; }

        /// <summary>
        /// 初始投放量
        /// </summary>
        public int StoreCount { get; set; }

    }

}
