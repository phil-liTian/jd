using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 经销商库存
    /// </summary>
    [Table("drp_stock_item")]
    public class DrpStockItem : DrpEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 经销商uid
        /// </summary>
        [Column("agent_id")]
        public long AgentID { get; set; }
    }
}
