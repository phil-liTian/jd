using Mc.Custom.Enum.ITC;
using System.Collections.Generic;

namespace Mc.Custom.Entity.ITC
{
    /// <summary>
    /// ITC 商户消费凭证设置
    /// </summary>
    public class ITCShopConsumeVoucher : LBaseMPEntity
    {
        /// <summary>
        /// 商户列表
        /// </summary>
        public List<ITCShopEntity> Shops { get; set; }
        /// <summary>
        /// 凭证类型
        /// </summary>
        public VoucherTypeEnum VoucherType { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class ITCShopEntity
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

    }
}
