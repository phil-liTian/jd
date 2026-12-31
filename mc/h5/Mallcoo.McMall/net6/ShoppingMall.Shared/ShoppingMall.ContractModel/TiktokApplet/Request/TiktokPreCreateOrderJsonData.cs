using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 抖音预下单节点msg实体
    /// </summary>
    public class TiktokPreCreateOrderJsonData
    {

        /// <summary>
        /// 抖音开平侧生成的订单号
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        /// 商品信息，详情见goods字段
        /// </summary>
        public List<Goods> goods { get; set; }

        /// <summary>
        /// 订单总价格，单位分  用户实付金额 = total_amount - discount
        /// </summary>
        public long total_amount { get; set; }

        /// <summary>
        /// 订单折扣，单位分
        /// </summary>
        public long discount { get; set; }

        /// <summary>
        /// 预下单时开发者定义的透传信息
        /// 对象OrderCpExtra
        /// </summary>
        public string cp_extra { get; set; }

        /// <summary>
        /// 订单创建时间，13 位时间戳，单位毫秒
        /// </summary>
        public long create_order_time { get; set; }

        /// <summary>
        /// 用户 OpenID
        /// </summary>
        public string open_id { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string phone_num { get; set; }

        /// <summary>
        /// 联系人姓名
        /// </summary>
        public string contact_name { get; set; }

        /// <summary>
        /// 小程序id
        /// </summary>
        public string app_id { get; set; }

        /// <summary>
        /// 用户的 UnionID
        /// </summary>
        public string union_id { get; set; }

        /// <summary>
        /// 抖音码/三方码类型：
        /// 0：三方码，开发者自行处理券码生成及展示，通过 push_delivery 接口推送核销状态。
        /// 1：抖音码，开平负责生券，开发者使用核销组件展示，使用验券准备和验券接口核销。
        /// </summary>
        public int delivery_type { get; set; }

        /// <summary>
        /// 营销算价结果信息，详情见字段描述
        /// </summary>
        public PriceCalculationDetail price_calculation_detail { get; set; }
    }

    /// <summary>
    /// 商品信息
    /// </summary>
    public class Goods
    {

        /// <summary>
        /// 商品图片链接
        /// </summary>
        public string img_url { get; set; }

        /// <summary>
        /// 商品标题
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 商品副标题
        /// </summary>
        public string sub_title { get; set; }

        /// <summary>
        /// 商品标签，对应 POI 多门店 SPU 同步的 sub_title，例如：随时退｜免预约｜提前 3 日预约 （“｜”是中文类型)
        /// </summary>
        public string labels { get; set; }

        /// <summary>
        /// 券的可用时间（目前仅用于展示），例如：“周一至周五可用”、“非节假日可用”
        /// </summary>
        public string date_rule { get; set; }

        /// <summary>
        /// 商品原价，单位分
        /// </summary>
        public long origin_price { get; set; }

        /// <summary>
        /// 商品去掉折扣后的单价，单位分
        /// </summary>
        public long price { get; set; }

        /// <summary>
        /// 购买的商品数量
        /// </summary>
        public long quantity { get; set; }

        /// <summary>
        /// 对应门店的 POI ID
        /// </summary>
        public string poi_id { get; set; }

        /// <summary>
        /// 商品 ID
        /// </summary>
        public string goods_id { get; set; }

        /// <summary>
        /// item_order_id 列表，id 个数与 quantity 一致
        /// </summary>
        public List<string> item_order_id_list { get; set; }

        /// <summary>
        /// 商品 ID 类别，1：POI 商品;2：非 POI 商品
        /// </summary>
        public int goods_id_type { get; set; }

        /// <summary>
        ///  item_order 相关信息
        /// </summary>
        public List<ItemOrderInfo> item_order_info { get; set; }
    }

    /// <summary>
    /// item_order 相关信息
    /// </summary>
    public class ItemOrderInfo
    {

        /// <summary>
        /// item 单 ID
        /// </summary>
        public string item_order_id { get; set; }

        /// <summary>
        /// 商品优惠后价格
        /// </summary>
        public long price { get; set; }
    }

    /// <summary>
    /// 价格详情
    /// </summary>
    public class PriceCalculationDetail
    {

        /// <summary>
        /// 算价维度类型 1： 计算到goods层 2： 计算到item层
        /// </summary>
        public int calculation_type { get; set; }

        /// <summary>
        /// goods层算价结果信息，详情见字段描述
        /// </summary>
        public List<GoodsDiscountDetail> goods_discount_detail { get; set; }

        /// <summary>
        /// order层算价结果信息，详情见字段描述
        /// </summary>
        public OrderDiscountDetail order_discount_detail { get; set; }

        /// <summary>
        /// item层算价结果信息，详情见字段描述
        /// </summary>
        public List<itemDiscountDetail> item_discount_detail { get; set; }
    }

    /// <summary>
    /// order层算价结果信息
    /// </summary>
    public class OrderDiscountDetail
    {

        /// <summary>
        /// 订单维度总优惠金额，单位分
        /// </summary>
        public long order_total_discount_amount { get; set; }

        /// <summary>
        /// 商品（sku）维度总优惠金额，单位分
        /// </summary>
        public long goods_total_discount_amount { get; set; }


        /// <summary>
        /// 营销明细，详情见字段描述
        /// </summary>
        public List<MarketingDetailInfo> marketing_detail_info { get; set; }


    }

    /// <summary>
    /// goods层算价结果信息
    /// </summary>
    public class GoodsDiscountDetail
    {

        /// <summary>
        /// 商品 id
        /// </summary>
        public string goods_id { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int quantity { get; set; }

        /// <summary>
        /// 商品总价，单位分
        /// </summary>
        public long total_amount { get; set; }

        /// <summary>
        /// 该商品总优惠金额
        /// 该商品的实付金额 = total_amount - discount_amount
        /// </summary>
        public long discount_amount { get; set; }

        /// <summary>
        /// 营销明细，详情见字段描述
        /// </summary>
        public List<MarketingDetailInfo> marketing_detail_info { get; set; }
    }

    public class itemDiscountDetail
    {

        /// <summary>
        /// 商品 id
        /// </summary>
        public string goods_id { get; set; }

        /// <summary>
        /// 商品总价，单位分
        /// </summary>
        public long goods_total_amount { get; set; }

        /// <summary>
        /// 单份商品总优惠金额
        /// 单份商品的实付金额 = total_amount - discount_amount
        /// </summary>
        public long goods_discount_amount { get; set; }

        /// <summary>
        /// 营销明细，详情见字段描述
        /// </summary>
        public List<MarketingDetailInfo> marketing_detail_info { get; set; }

    }

    /// <summary>
    /// 营销明细
    /// </summary>
    public class MarketingDetailInfo
    {

        /// <summary>
        /// 营销 ID（用户身份 ID、优惠券 ID、积分 ID 或者活动 ID）
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 营销类型，
        /// 1：用户身份
        /// 2：优惠券
        /// 3：积分
        /// 4：活动
        /// </summary>
        public int type { get; set; }

        /// <summary>
        /// 该营销策略优惠金额，单位分
        /// </summary>
        public long discount_amount { get; set; }

        /// <summary>
        /// 营销名称
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 营销备注
        /// </summary>
        public string note { get; set; }

        /// <summary>
        /// 营销适用维度：1：订单维度;2：商品维度
        /// </summary>
        public int discount_range { get; set; }

        /// <summary>
        /// 营销子类型
        /// </summary>
        public string subtype { get; set; }

        /// <summary>
        /// 不同 type 含义不同，比如 type 为 4 时指积分值
        /// </summary>
        public long value { get; set; }

        /// <summary>
        /// 营销类别 1：商家 2：平台
        /// </summary>
        public int kind { get; set; }

        /// <summary>
        /// 创建人类型1：抖音平台2：抖音来客—商家3：小程序商家
        /// </summary>
        public int creator_type { get; set; }
    }


    /// <summary>
    /// 透传字段对象
    /// </summary>
    public class OrderCpExtra
    {
        /// <summary>
        /// 支付中心支付单号
        /// </summary>
        public string pay_order_id { get; set; }
    }
}
