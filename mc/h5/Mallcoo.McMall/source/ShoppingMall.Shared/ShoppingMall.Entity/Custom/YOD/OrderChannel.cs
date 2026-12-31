using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 分销--订单所属渠道
    /// </summary>
    [Table("drp_order_channel")]
    public class DrpOrderChannel:Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///id
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 分销订单ID
        /// </summary>
        [Column("order_id")]
        public long OrderID { get; set; }

        /// <summary>
        /// 渠道编码
        /// </summary>
        [Column("channel_code")]
        public int ChannelCode { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        [Column("channel_desc")]
        public string ChannelDesc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; }
    }
}
