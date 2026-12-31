using Mc.CouponCenter.Enum;

namespace Mc.Incentive.MP.ContractModel
{
    /// <summary>
    /// 查询返回卡券显示实体
    /// </summary>
    public class RuleCouponModel
    {
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 卡券有效期
        /// </summary>
        public string YXQ { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 库存（券本身）
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 可用库存（券本身）
        /// </summary>
        public long StoreOverCount { get; set; }

        /// <summary>
        /// 单次发放量
        /// </summary>
        public int SendCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutStoreCount { get; set; }

        /// <summary>
        /// 投放剩余量
        /// </summary>
        public int PutStoreOverCount { get; set; }

        /// <summary>
        /// 商场或商家
        /// </summary>
        public string MallOrShopName { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 卡券类型名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 唯一值
        /// </summary>
        public string GUID { get; set; }

        /// <summary>
        /// 是否开启口令核销
        /// </summary>
        public bool IsPwdForVerify { get; set; }

    }
}
