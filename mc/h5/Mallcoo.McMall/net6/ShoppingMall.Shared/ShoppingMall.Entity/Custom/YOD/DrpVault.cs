using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 钱包
    /// </summary>
    [Table("drp_vault")]
    public class DrpVault : DrpEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        ///分销用户ID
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
        /// 金额
        /// </summary>
        [Column("amount")]
        public decimal Amount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpVault() {
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
        }
    }
}
