using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.McOpenAPI.McOpenAPI10ContractModel
{
    #region Request
    /// <summary>
    /// BI事件数据导入
    /// </summary>
    public class BIEvnetRequest
    {
        /// <summary>
        /// 事件类型
        /// </summary>
        public int EventType { get; set; }
        /// <summary>
        /// 对应事件数据（标准Json字符串，需UrlEncode，UTF-8 (UrlEncode)编码）
        /// </summary>
        public string EventData { get; set; }
    }
    /// <summary>
    /// 事件数据
    /// </summary>
    public abstract class BIEventData
    {
        /// <summary>
        /// 唯一ID
        /// </summary>
        public string unique_id { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime time { get; set; }
        /// <summary>
        /// 事件类型
        /// </summary>
        /// <returns></returns>
        public abstract int GetEventType();
    }
    /// <summary>
    /// 视频客流103001
    /// </summary>
    public class BIEvent103001 : BIEventData
    {

        public override int GetEventType()
        {
            return 103001;
        }
        /// <summary>
        /// 楼层ID
        /// </summary>
        public string floor_id { get; set; }
        /// <summary>
        /// 楼层名
        /// </summary>
        public string floor_name { get; set; }
        /// <summary>
        /// 客流量
        /// </summary>
        public int traffic_flow { get; set; }
        /// <summary>
        /// 离店人数
        /// </summary>
        public int leaving_num { get; set; }
        /// <summary>
        /// 访客人数
        /// </summary>
        public int vistor_num { get; set; }
        /// <summary>
        /// 点位名称
        /// </summary>
        public string position { get; set; }
        /// <summary>
        /// 区域
        /// </summary>
        public string mall_area { get; set; }
        /// <summary>
        /// 点位类型
        /// </summary>
        public string position_type { get; set; }
        /// <summary>
        /// 逗留时长（分钟）
        /// </summary>
        public decimal duration { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string device_id { get; set; }
        /// <summary>
        /// 滞留人数
        /// </summary>
        public int stay_num { get; set; }
        /// <summary>
        /// 访客性别（男、女）
        /// </summary>
        public string vistor_gender { get; set; }
        /// <summary>
        /// 日均游逛店铺数（游逛个数）
        /// </summary>
        public int arrive_shop_count { get; set; }
    }

    /// <summary>
    /// 店铺视频客流
    /// </summary>
    public class BIEvent103003 : BIEventData
    {

        public override int GetEventType()
        {
            return 103003;
        }
        /// <summary>
        /// 第三方商家编号（shop_code、shop_id、dev_shop_id任一必填）
        /// </summary>
        public string shop_code { get; set; }
        /// <summary>
        /// 商家ID（shop_code、shop_id、dev_shop_id任一必填）
        /// </summary>
        public string shop_id { get; set; }
        /// <summary>
        /// 第三方商家开发者ID（shop_code、shop_id、dev_shop_id任一必填）
        /// </summary>
        public string dev_shop_id { get; set; }
        /// <summary>
        /// 离店人数
        /// </summary>
        public int leaving_num { get; set; }
        /// <summary>
        /// 访客人数
        /// </summary>
        public int vistor_num { get; set; }
        /// <summary>
        /// 点位名称
        /// </summary>
        public string position { get; set; }
        /// <summary>
        /// 逗留时长（分钟）
        /// </summary>
        public double duration { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string device_id { get; set; }
    }

    /// <summary>
    /// 商家销售V2
    /// </summary>
    public class BIEvent401002 : BIEventData
    {

        public override int GetEventType()
        {
            return 401002;
        }
        /// <summary>
        /// 商家名
        /// </summary>
        public string shop_name { get; set; }
        /// <summary>
        /// 第三方商家编号，对应Mallcoo系统的shopcode（shop_code、shop_id、dev_shop_id任一必填）
        /// </summary>
        public string shop_code { get; set; }
        /// <summary>
        /// 商家ID，是Mallcoo系统生成的id（shop_code、shop_id、dev_shop_id任一必填）
        /// </summary>
        public string shop_id { get; set; }
        /// <summary>
        /// 该商户在本开发者中的唯一编号（shop_code、shop_id、dev_shop_id任一必填）
        /// </summary>
        public string dev_shop_id { get; set; }
        /// <summary>
        /// 流水号
        /// </summary>
        public string order_id { get; set; }
        /// <summary>
        /// 应付金额（总金额)
        /// </summary>
        public double order_total_price { get; set; }
        /// <summary>
        /// 实付金额
        /// </summary>
        public double payment_amount { get; set; }
        /// <summary>
        /// 支付明细列表
        /// </summary>
        public List<PaymentDetail> payment_details { get; set; }
        /// <summary>
        /// 优惠明细列表
        /// </summary>
        public List<DiscountDetail> discount_details { get; set; }
        /// <summary>
        /// 第三方金额
        /// </summary>
        public double thirdparty_amount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double discount_amount { get; set; }
        /// <summary>
        /// 税费金额
        /// </summary>
        public double tax_amount { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string member_card_id { get; set; }
        /// <summary>
        /// 消费笔数
        /// </summary>
        public int sales_number { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 事件来源
        /// </summary>
        public string event_source { get; set; }
        /// <summary>
        /// 支付方式（如现金、支付宝、微信等）
        /// </summary>
        public string payment_method { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string other { get; set; }
    }

    /// <summary>
    /// CRM消费积分数据
    /// </summary>
    public class BIEvent504002 : BIEventData
    {
        public override int GetEventType()
        {
            return 504002;
        }
        /// <summary>
        /// 会员卡号（member_card_id、mobile任一必填）
        /// </summary>
        public string member_card_id { get; set; }
        /// <summary>
        /// 用户手机号（member_card_id、mobile任一必填）
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 事件来源
        /// </summary>
        public string event_source { get; set; }
        /// <summary>
        /// 事件场景：线下、线上
        /// </summary>
        public string event_scene { get; set; }
        /// <summary>
        /// 商家名
        /// </summary>
        public string shop_name { get; set; }
        /// <summary>
        /// 第三方商家编号，对应Mallcoo系统的shopcode（shop_code、shop_id、dev_shop_id任一必填）
        /// </summary>
        public string shop_code { get; set; }
        /// <summary>
        /// 商家ID，是Mallcoo系统生成的id（shop_code、shop_id、dev_shop_id任一必填）
        /// </summary>
        public long shop_id { get; set; }
        /// <summary>
        /// 商品名
        /// </summary>
        public string product_name { get; set; }
        /// <summary>
        /// 流水号
        /// </summary>
        public string order_id { get; set; }
        /// <summary>
        /// 实付金额
        /// </summary>
        public double? payment_amount { get; set; }
        /// <summary>
        /// 支付明细列表
        /// </summary>
        public List<PaymentDetail> payment_details { get; set; }
        /// <summary>
        /// 优惠明细列表
        /// </summary>
        public List<DiscountDetail> discount_details { get; set; }
        /// <summary>
        /// 动作类型（消费积分、退货退积分）
        /// </summary>
        public string action_type { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double? bonus { get; set; }
        /// <summary>
        /// 积分变动渠道
        /// </summary>
        public string bonus_scene { get; set; }
        /// <summary>
        /// 订单笔数（“1”代表消费；“-1"代表全部退货退积分；"0"代表部分退货退积分）
        /// </summary>
        public double? order_product_amount { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string other { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public double? order_total_price { get; set; }
    }


    /// <summary>
    /// 缴纳停车费
    /// </summary>
    public class BIEvent909001 : BIEventData
    {
        public override int GetEventType()
        {
            return 909001;
        }
        public string member_card_id { get; set; }
        public string mobile { get; set; }
        public string park_plate_no { get; set; }
        public string event_source { get; set; }
        public string event_scene { get; set; }
        public string order_id { get; set; }
        public string park_name { get; set; }
        public DateTime? in_time { get; set; }
        public DateTime? out_time { get; set; }
        public double duration { get; set; }
        public double order_total_price { get; set; }
        public double payment_amount { get; set; }
        public double coupon_amount { get; set; }
        public double coupon_duration { get; set; }
        public double bonus { get; set; }
        public double bonus_amount { get; set; }
        public double bonus_duration { get; set; }
        public double mall_duration { get; set; }
        public double mall_amount { get; set; }
        public double member_amount { get; set; }
        public double member_duration { get; set; }
        public double total_free_amount { get; set; }
        public string payment_method { get; set; }
        public string car_type { get; set; }
        public string entrance { get; set; }
        public string exit { get; set; }
        public string payment_type { get; set; }
        public DateTime? payment_time { get; set; }
        public string refund_status { get; set; }
        public string discount_status { get; set; }
        public string status { get; set; }
        public string park_attr { get; set; }
        public double exception_amount { get; set; }
    }

    /// <summary>
    /// 车辆进出场
    /// </summary>
    public class BIEvent909002 : BIEventData
    {
        public override int GetEventType()
        {
            return 909002;
        }
        public string member_card_id { get; set; }
        public string mobile { get; set; }
        public string park_plate_no { get; set; }
        public string event_source { get; set; }
        public string event_scene { get; set; }
        public string park_name { get; set; }
        public string access_direction { get; set; }
        public string car_type { get; set; }
        public string entrance { get; set; }
        public string exit { get; set; }
        public bool is_reserve { get; set; }
        public string park_attr { get; set; }
        public double duration { get; set; }
    }

    /// <summary>
    /// 预约停车
    /// </summary>
    public class BIEvent909003 : BIEventData
    {
        public override int GetEventType()
        {
            return 909003;
        }
        /// <summary>
        /// 会员卡号（member_card_id、mobile、park_plate_no任一必填）
        /// </summary>
        public string member_card_id { get; set; }
        /// <summary>
        /// 手机号（member_card_id、mobile、park_plate_no任一必填）
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 车牌号（member_card_id、mobile、park_plate_no任一必填）
        /// </summary>
        public string park_plate_no { get; set; }
        /// <summary>
        /// 预约停车进场时间
        /// </summary>
        public DateTime? in_time { get; set; }
        /// <summary>
        /// 预约停车离场时间
        /// </summary>
        public DateTime? out_time { get; set; }
        /// <summary>
        /// 预约停车时长（分钟）
        /// </summary>
        public double? duration { get; set; }
        /// <summary>
        /// 预约状态：预约成功、预约失败等
        /// </summary>
        public string status { get; set; }
    }

    /// <summary>
    /// 支付明细
    /// </summary>
    public class PaymentDetail
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        public string pay_method { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public double pay_amount { get; set; }
    }
    /// <summary>
    /// 优惠明细
    /// </summary>
    public class DiscountDetail
    {
        /// <summary>
        /// 优惠方式（如优惠券、积分抵扣、满减、折扣等）
        /// </summary>
        public string discount_type { get; set; }
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string discount_name { get; set; }
        /// <summary>
        /// 优惠ID（如优惠券编号）
        /// </summary>
        public string discount_id { get; set; }
        /// <summary>
        /// 抵扣金额（如券抵扣金额、积分抵扣金额等）
        /// </summary>
        public double discount_amount { get; set; }
        /// <summary>
        /// 其他
        /// </summary>
        public string other { get; set; }
    }
    #endregion

    #region Response
    /// <summary>
    /// BI事件导入
    /// </summary>
    public class BIEventResponse : BaseResponse<BIEventResponseData>
    {

    }
    /// <summary>
    /// BI事件导入接口返回
    /// </summary>
    public class BIEventResponseData
    {
        /// <summary>
        /// TraceID
        /// </summary>
        public string TraceID { get; set; }
    }
    #endregion
}
