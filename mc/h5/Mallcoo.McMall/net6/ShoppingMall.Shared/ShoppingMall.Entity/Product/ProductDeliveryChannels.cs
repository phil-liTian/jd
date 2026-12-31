using Mc.Mall.Enum;
using ShoppingMall.Enum;
using ShoppingMall.Enum.ProductDelivery;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{

    /// <summary>
    /// 商品投放渠道
    /// </summary>
    [Table("product_delivery_channels")]
    public class ProductDeliveryChannels : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [Column("mall_id")]
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        [Column("product_id")]
        public long ProductID { get; set; }


        /// <summary>
        /// 关联第三方商品ID
        /// </summary>
        [Column("third_product_id")]
        public string ThirdProductID { get; set; } = "";

        /// <summary>
        /// 渠道类型
        /// </summary>
        [Column("channel_type")]
        public DeliveryChannelType ChannelType { get; set; }


        /// <summary>
        /// 投放商品状态
        /// </summary>
        [Column("sale_status")]
        public DeliveryChannelStatus SaleStatus { get; set; } = DeliveryChannelStatus.None;

        /// <summary>
        /// 审批/上下架失败原因
        /// </summary>
        [Column("fail_msg")]
        public string FailMsg { get; set; } = "";

        /// <summary>
        /// 备注字段
        /// </summary>
        [Column("remark")]
        public string Remark { get; set; } = "";

        /// <summary>
        /// 仅直播间展示（抖音小程序）
        /// </summary>
        [Column("only_liveBroadcast")]
        public bool OnlyLiveBroadcast { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Column("biz_status")]
        public Status Status { get; set; } = Status.Normal;

        /// <summary>
        /// 是否删除
        /// </summary>
        [Column("is_delete")]
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        [Column("create_id")]
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Column("creator")]
        public string Creator { get; set; }
        /// <summary>
        /// 更新者ID
        /// </summary>
        [Column("update_id")]
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        [Column("updator")]
        public string Updator { get; set; }
    }
}
