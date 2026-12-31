using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Model
{
    /// <summary>
    /// 预下单返回Data实体
    /// </summary>
    public class TiktokPreCreateOrderModel
    {
        /// <summary>
        /// 开发者的单号，长度小于等于 64 byte
        /// </summary>
        public string out_order_no { get; set; }

        /// <summary>
        /// 支付超时时间，单位秒，例如 300 表示 300 秒后过期；不传或传 0 会使用默认值 300。
        /// </summary>
        public long pay_expire_seconds { get; set; }

        /// <summary>
        /// 订单详情页信息
        /// </summary>
        public OrderEntrySchema order_entry_schema { get; set; }

        /// <summary>
        /// 券的有效期，注意：
        /// 非 POI 商品必传，POI 商品会从 POI 库里查询有效期信息，不会使用开发者传的数据。
        /// 如果是非 POI 商品，每个 goods_id 都要传券的有效期信息，否则会下单失败。
        /// </summary>
        public List<OrderValidTime> order_valid_time { get; set; }

        /// <summary>
        /// 订单的商品相关信息(非必填)
        /// </summary>
        public List<OrderGoodsInfo> order_goods_info { get; set; }

        /// <summary>
        /// 支付结果通知地址，必须是 HTTPS 类型。
        /// 若不填，默认使用在行业模板配置-消息通知中设置的支付回调地址。
        /// </summary>
        public string pay_notify_url { get; set; }

        /// <summary>
        /// 开发者指定核销类型。如有三方码场景，可通过此参数指定。请注意指定三方码参数需要申请白名单，不在白名单内的此订单会做下单失败处理。
        /// 有效值： 0：无特殊处理 1： 三方码方案 其他：其他值都会按照0值处理
        /// </summary>
        public int cp_delivery_type { get; set; } = 1;


        /// <summary>
        /// 开发者可通过此参数指定此订单的核销二维码的跳转 URL。
        /// 如果是闭环核销，开平的核销组件会使用此 URL 生成二维码，商家核销时即可实现跳转到指定 URL。
        /// 如果传该参数，必须是 HTTPS 链接，长度小于等于 256 字节。不满足要求的会导致预下单失败。
        /// </summary>
        public string delivery_qrcode_redirect { get; set; }
    }

    /// <summary>
    /// 订单详情页跳转信息
    /// </summary>
    public class OrderEntrySchema
    {

        /// <summary>
        /// 订单详情页跳转路径，没有前导的“/”，长度 <= 512 byte
        /// </summary>
        public string path { get; set; }

        /// <summary>
        /// 订单详情页路径参数，自定义的 json 结构，序列化成字符串存入该字段，平台不限制，
        /// 但是写入的内容需要能够保证生成访问订单详情的 schema 能正确跳转到小程序内部的订单详情页，长度须 <= 512byte
        /// </summary>
        public string @params { get; set; }
    }

    /// <summary>
    /// 券有效期
    /// </summary>
    public class OrderValidTime
    {

        /// <summary>
        /// 商品 id
        /// </summary>
        public string goods_id { get; set; }

        /// <summary>
        /// 券的有效期开始时间，单位毫秒，须大于  0
        /// </summary>
        public long valid_start_time { get; set; }

        /// <summary>
        /// 券的有效期结束时间，单位毫秒，须大于 0，且须大于 valid_start_time 和当前时间
        /// </summary>
        public long valid_end_time { get; set; }

        /// <summary>
        /// 券的相对有效时间，单位毫秒，须大于 0
        /// 与 valid_start_time、valid_end_time 组合，至少回传一个，否则会下单失败
        /// 都合法优先使用 valid_start_time、valid_end_time 组合
        /// 当 valid_duration 有效时，券的有效期开始时间 S = 订单支付完成时间，券的有效期结束时间 E = 1天 + 向下按天截断（S + valid_duration)）
        /// </summary>
        public long valid_duration { get; set; }
    }

    /// <summary>
    /// 订单商品信息
    /// </summary>
    public class OrderGoodsInfo
    {
        /// <summary>
        /// 商品id
        /// </summary>
        public string goods_id { get; set; }
    }
}

