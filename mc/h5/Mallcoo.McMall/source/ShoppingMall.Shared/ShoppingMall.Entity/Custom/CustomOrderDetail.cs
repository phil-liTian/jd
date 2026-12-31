using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 定制单明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomOrderDetail : BaseEntity,  Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 原订单ID（Order表）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 原订单明细 Id
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 订单退款总金额
        /// </summary>
        public double BackTotalPrice { get; set; }

        /// <summary>
        /// 订单退款总积分
        /// </summary>
        public double BackTotalPoints { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品Sku编码
        /// </summary>
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }

        /// <summary>
        /// 服务费-寄存总费用
        /// </summary>
        public double ServiceFee { get; set; }

        /// <summary>
        /// 服务费 目前酒鬼酒寄存服务费-积分
        /// </summary>
        public decimal ServiceBonus { get; set; }


        /// <summary>
        /// 原服务费-寄存总费用
        /// </summary>
        public decimal OrlServiceFee { get; set; }

        /// <summary>
        /// 退服务费-寄存总费用
        /// </summary>
        public double BackServiceFee { get; set; }


        /// <summary>
        /// 退服务费 目前酒鬼酒寄存服务费-积分
        /// </summary>
        public decimal BackServiceBonus { get; set; }

        /// <summary>
        /// 单价 (TotalPrice-ServiceFee)/Quantity
        /// </summary>
        public double SalePrice { get; set; }

        /// <summary>
        /// 单价积分 TotalPoints/Quantity
        /// </summary>
        public double SalePoints { get; set; }


        /// <summary>
        /// 原销售价；没有打折之前的价格
        /// </summary>
        public double OrlSalePrice { get; set; }

        /// <summary>
        /// 原商品的积分：没有折扣之前的积分
        /// </summary>
        public double OrlSalePoint { get; set; }

        /// <summary>
        /// 明细状态
        /// </summary>
        public COrderDetailStatus COrderDetailStatus { get; set; }

        /// <summary>
        /// 占用经销商库存
        /// </summary>
        public int AgentStock { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActID { get; set; }


        /// <summary>
        /// 成本价
        /// </summary>
        public decimal? CostPrice { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomOrderDetail() {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
