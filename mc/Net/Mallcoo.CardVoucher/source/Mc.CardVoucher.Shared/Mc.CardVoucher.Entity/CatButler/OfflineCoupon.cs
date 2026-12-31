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
    /// 线下主动发券
    /// </summary>
    public class OfflineCoupon : IAutoIncr<long>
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
        /// 发放商场用户ID集合
        /// </summary>
        public List<JoinMallUser> JoinMallUserIDList { get; set; }

        /// <summary>
        /// 参与商家
        /// </summary>
        public JoinShop JoinShop { get; set; }

        /// <summary>
        /// 初始投放量
        /// </summary>
        public int StoreCount { get; set; }

        ///// <summary>
        ///// 剩余库存
        ///// </summary>
        //public int StoreOverCount { get; set; }

        /// <summary>
        /// 领取量(通过投放-剩余)
        /// </summary>
        //public int ReceiveCount { get; set; }

        ///// <summary>
        ///// 核销量
        ///// </summary>
        //public int VerificationCount { get; set; }


        /// <summary>
        /// 每人最多领取数量（输入数字正整数）
        /// </summary>
        public int EPMaxGet { get; set; }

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
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }
    }

    /// <summary>
    /// 商场用户
    /// </summary>
    public class JoinMallUser
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UName { get; set; }

    }

    public class JoinShopS
    {
        /// <summary>
        /// 仅用于转换
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }
    }
}
