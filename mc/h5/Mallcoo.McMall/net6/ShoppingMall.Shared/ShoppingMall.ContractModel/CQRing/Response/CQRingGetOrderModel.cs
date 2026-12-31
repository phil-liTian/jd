using Mc.Mall.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.CQRing.Response
{
    /// <summary>
    /// 获取订单信息
    /// </summary>
    public class CQRingGetOrderModel
    {
        /// <summary>
        /// 订单主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方交易单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        ///商品总费用
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 订单状态描述
        /// </summary>
        public string OrderStatusDesc { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }


        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }


        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }


        /// <summary>
        /// 乡镇、街道名称
        /// </summary>
        public string Town { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 客户备注
        /// </summary>
        public string ClientRemark { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 运费
        /// </summary>
        public decimal PostFee { get; set; }

        /// <summary>
        /// 发货方式
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 付款时间
        /// </summary>
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 支付方式id（支付宝、微信、平安付、……）
        /// </summary>
        public PayType PayType { get; set; }


        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商铺编码
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 商户信息
        /// </summary>
        public CQRingShopModel ShopInfo { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        public List<CQRingOrderDetialModel> Products { get; set; }

        /// <summary>
        /// 优惠信息
        /// </summary>
        public List<CQRingPromotionModel> PromotionList { get; set; }

        public CQRingGetOrderModel()
        {
            Products = new List<CQRingOrderDetialModel>();
            ShopInfo=new CQRingShopModel();
            PromotionList = new List<CQRingPromotionModel>();
        }
    }

    public class CQRingPromotionModel {

        /// <summary>
        /// 优惠类型
        /// </summary>
        public PromotionCatetory PromotionType { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal PromotionPrice { get; set; }

        /// <summary>
        /// 优惠的积分
        /// </summary>
        public decimal PromotionPoints { get; set; }
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string PromotionName { get; set; }
    }


    public class CQRingShopModel
    {

        /// <summary>
        /// 别名
        /// </summary>
        public string Alias { get; set; }

        /// <summary>
        /// 一级业态
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 二级业态
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商铺类型  1|普通 2|餐饮 3|影院 4|KTV 5|冰场 6|公共设施
        /// </summary>
        public int ShopType { get; set; }

        /// <summary>
        /// 商铺logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 商铺地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string ContactNo { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 街区
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 营业状态 1 营业中 2 停止营业  3 装修中 4 即将开业
        /// </summary>
        public int OpStatus { get; set; }

    }

    /// <summary>
    /// 订单商品明细
    /// </summary>
    public class CQRingOrderDetialModel
    {
        /// <summary>
        /// 商品 id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 商品图片 url
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// 商品购买数量
        /// </summary>
        public int BuyCount { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int RefundCount { get; set; }

        /// <summary>
        /// 商品原价总额(商品 单价* 数量)，单位：元
        /// </summary>
        public decimal OriginProductFee { get; set; }

        /// <summary>
        /// 自提地址
        /// </summary>
        public string PickupAddress { get; set; }

        /// <summary>
        /// 自提订单领取最晚时间
        /// </summary>
        public string PickupDeadtime { get; set; }

        /// <summary>
        /// 商品现价总额（商品售卖单价*数量），单位：元
        /// </summary>
        public decimal ProductFee { get; set; }

        /// <summary>
        ///  商品类别
        /// </summary>
        public ProductPrepaidType ProductPrepaidType { get; set; }

        /// <summary>
        /// 是否支持退款退货
        /// </summary>
        public bool SupportRefund { get; set; }

        /// <summary>
        /// 退单状态 0 表示无退情况
        /// </summary>
        public int RefundStatus { get; set; }
    }
}
