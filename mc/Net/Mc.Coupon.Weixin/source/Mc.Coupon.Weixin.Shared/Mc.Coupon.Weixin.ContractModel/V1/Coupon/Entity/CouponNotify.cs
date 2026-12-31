using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.ContractModel.V1.Coupon.Entity
{
    /// <summary>
    /// 回调通知解密实体
    /// </summary>
    public class CouponNotify
    {
        /// <summary>
        /// 批次创建方商户号
        /// </summary>
        public string stock_creator_mchid { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        public string stock_id { get; set; }
        /// <summary>
        /// 代金券id
        /// </summary>
        public string coupon_id { get; set; }
        /// <summary>
        /// 单品优惠特定信息
        /// </summary>
        public DiscountOff singleitem_discount_off { get; set; }
        /// <summary>
        /// 减至优惠特定信息
        /// </summary>
        public DiscountTo discount_to { get; set; }
        /// <summary>
        /// 代金券名称
        /// </summary>
        public string coupon_name { get; set; }
        /// <summary>
        /// 代金券状态：SENDED-可用，USED-已实扣，EXPIRED-已过期
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 代金券描述
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 领券时间
        /// </summary>
        public string create_time { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public string coupon_type { get; set; }
        /// <summary>
        /// 是否无资金流
        /// </summary>
        public bool no_cash { get; set; }
        /// <summary>
        /// 可用开始时间
        /// </summary>
        public string available_begin_time { get; set; }
        /// <summary>
        /// 可用结束时间
        /// </summary>
        public string available_end_time { get; set; }
        /// <summary>
        /// 是否单品优惠
        /// </summary>
        public bool singleitem { get; set; }
        /// <summary>
        /// 普通满减券信息
        /// </summary>
        public CouponInformation normal_coupon_information { get; set; }
        /// <summary>
        /// 实扣代金券信息
        /// </summary>
        public ConsumeInformation consume_information { get; set; }
        public CouponNotify()
        {
            singleitem_discount_off = new DiscountOff();
            discount_to = new DiscountTo();
            normal_coupon_information = new CouponInformation();
            consume_information = new ConsumeInformation();
        }
    }
    /// <summary>
    /// 单品优惠特定信息
    /// </summary>
    public class DiscountOff
    {
        /// <summary>
        /// 单品最高优惠价格，单位分
        /// </summary>
        public long single_price_max { get; set; }
    }
    /// <summary>
    /// 减至优惠特定信息
    /// </summary>
    public class DiscountTo
    {
        /// <summary>
        /// 减至后优惠单价	
        /// </summary>
        public long cut_to_price { get; set; }
        /// <summary>
        /// 最高价格
        /// </summary>
        public long max_price { get; set; }
    }
    /// <summary>
    /// 普通满减券信息
    /// </summary>
    public class CouponInformation
    {
        /// <summary>
        /// 面额，单位分
        /// </summary>
        public long coupon_amount { get; set; }
        /// <summary>
        /// 使用券金额门槛，单位分
        /// </summary>
        public long transaction_minimum { get; set; }
    }
    /// <summary>
    /// 实扣代金券信息(核销信息)
    /// </summary>
    public class ConsumeInformation
    {
        /// <summary>
        /// 核销时间
        /// </summary>
        public string consume_time { get; set; }
        /// <summary>
        /// 核销商户号
        /// </summary>
        public string consume_mchid { get; set; }
        /// <summary>
        /// 核销订单号
        /// </summary>
        public string transaction_id { get; set; }
        /// <summary>
        /// 单品信息
        /// </summary>
        public GoodsDetail goods_detail { get; set; }
        public ConsumeInformation()
        {
            goods_detail = new GoodsDetail();
        }
    }
    /// <summary>
    /// 单品信息
    /// </summary>
    public class GoodsDetail
    {
        /// <summary>
        /// 单品编码 
        /// </summary>
        public string goods_id { get; set; }
        /// <summary>
        /// 单品数量
        /// </summary>
        public int quantity { get; set; }
        /// <summary>
        /// 单品单价
        /// </summary>
        public int price { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public int discount_amount { get; set; }
    }
}