using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 猫管家2.0主动发券表
    /// </summary>
    public class CatSendCoupon : IAutoIncr<long>
    {
        /// <summary>
        /// 主动发券ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        [BsonElement(CardVoucherRule.CVRID)]
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string CardVoucherRuleNO { get; set; }
        /// <summary>
        /// 卡券模板名称
        /// </summary>
        public string CardVoucherRuleName { get; set; }
        
        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 发券方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 发放商场用户集合
        /// </summary>
        public List<JoinMallUser> JoinMallUserIDList { get; set; }

        /// <summary>
        /// 属性类型（选择商家时显示  默认代发）
        /// </summary>
        public AttributeType AttributeType { get; set; }

        /// <summary>
        /// 参与商家
        /// </summary>
        public JoinShop JoinShop { get; set; }
        
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastUpdateTime { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人Name
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 每人最多领取数量（输入数字正整数）
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 每人每日最多领取数量（输入数字正整数）
        /// </summary>
        public int EPEDMaxGet { get; set; }

        /// <summary>
        /// 初始投放量
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CatSendCoupon()
        {
            AttributeType = AttributeType.None;
            JoinShop = new JoinShop();
            JoinMallUserIDList = new List<JoinMallUser>();
        }

    }
}
