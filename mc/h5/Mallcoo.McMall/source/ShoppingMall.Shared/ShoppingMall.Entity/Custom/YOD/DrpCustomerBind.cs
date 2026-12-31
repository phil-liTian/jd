using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{

    /// <summary>
    /// 客户绑定关系
    /// </summary>
    [Table("drp_customer_bind")]
    public class DrpCustomerBind: DrpEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        [Column("project_id")]
        public long ProjectID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [Column("user_id")]
        public long UserID { get; set; }

        /// <summary>
        /// 电商C端用户ID
        /// </summary>
        [Column("customer_id")]
        public long CustomerID { get; set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        [Column("bind_time")]
        public DateTime BindTime { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        [Column("status")]
        public Status Status { get; set; }
    }
}
