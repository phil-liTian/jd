using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{

    /// <summary>
    /// 钱包记录
    /// </summary>
    [Table("drp_vault_xact")]
    public class DrpVaultXact : DrpEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        ///C端用户ID
        /// </summary>
        [Column("user_id")]
        public long UserID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }

        /// <summary>
        /// 支付中心账号ID 仅分销员
        /// </summary>
        [Column("pay_id")]
        public long PayID { get; set; }

        /// <summary>
        /// 分销订单ID
        /// </summary>
        [Column("order_id")]
        public long OrderID { get; set; }

        /// <summary>
        /// 财务类型：1-AP(应付) | 2-AR(应收)
        /// </summary>
        [Column("side")]
        public DrpFinanceType Side { get; set; }



        /// <summary>
        /// 金额来源类型：1-佣金 | 2-货款 | 3-平台抽成 | 9-其他
        /// </summary>
        [Column("type")]
        public DrpChargeType Type { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Column("amount")]
        public decimal Amount { get; set; }
    }
}
