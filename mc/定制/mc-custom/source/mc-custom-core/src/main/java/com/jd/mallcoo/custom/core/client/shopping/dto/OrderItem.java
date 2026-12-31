package com.jd.mallcoo.custom.core.client.shopping.dto;


import com.jd.mallcoo.custom.common.utils.DateTimeUtil;

import java.time.LocalDateTime;

public class OrderItem {
    //
    // 摘要:
    //     自增主键
    public Long ID ;

    //
    // 摘要:
    //     订单流水号
    public String OrderNo ;

    //
    // 摘要:
    //     订单交易ID（支付用）
    public Long OrderTradeID ;

    //
    // 摘要:
    //     订单交易流水号
    public String OrderTradeNo ;

    //
    // 摘要:
    //     商场ID
    public Long MallID ;

    //
    // 摘要:
    //     商户ID
    public Long ShopID ;

    //
    // 摘要:
    //     商户第三方编码
    public String ShopCode ;

    //
    // 摘要:
    //     渠道ID，因为订单按渠道拆单了，所有每个订单都仅存在唯一渠道
    public Long ChannelID ;

    //
    // 摘要:
    //     下单人ID
    public Long UID ;

    //
    // 摘要:
    //     下单人
    public String UserName ;

    //
    // 摘要:
    //     下单人手机号
    public String Mobile ;

    //
    // 摘要:
    //     下单人会员卡卡号
    public String CardNo ;

    //
    // 摘要:
    //     配送方式
    public Integer TransportFormType ;

    //
    // 摘要:
    //     发货方式
    public Integer DeliverType ;

    //
    // 摘要:
    //     发货人地址
    public String SendAddress ;

    //
    // 摘要:
    //     收货人
    public String Receiver ;

    //
    // 摘要:
    //     收货人电话
    public String ReceiverPhone ;

    //
    // 摘要:
    //     所属省id
    public Integer ProvinceID ;

    //
    // 摘要:
    //     所属省份名称
    public String Province ;

    //
    // 摘要:
    //     所属城市ID
    public Integer CityID ;

    //
    // 摘要:
    //     所属城市名称
    public String City ;

    //
    // 摘要:
    //     所属街区ID
    public Integer DistrictID ;

    //
    // 摘要:
    //     所属街区名称
    public String District ;

    //
    // 摘要:
    //     乡镇、街道ID
    public Integer TownID ;

    //
    // 摘要:
    //     乡镇、街道名称
    public String Town ;

    //
    // 摘要:
    //     收货地址
    public String ReceiveAddress ;

    //
    // 摘要:
    //     支付方式id（支付宝、微信、平安付、……） 当只使用积分抵扣时，此列为 0(NoSelect)
    public Integer PayType ;

    //
    // 摘要:
    //     整单积分抵扣金额
    public Double OrderPointsDeductionPrice ;

    //
    // 摘要:
    //     商品总销售金额(由orderDetail.SubTotalPrice汇总),未包含运费PostFee
    public Double TotalPrice ;

    //
    // 摘要:
    //     总抵扣积分(由orderDetail.SubTotalPoints汇总),未包含运费PostFeeToBonus
    public Double TotalPoints ;

    //
    // 摘要:
    //     总优惠金额（由orderDetail.DiscountPrice * orderDetail.Quantity汇总）
    public Double TotalDiscountPrice ;

    //
    // 摘要:
    //     总优惠积分（由orderDetail.DiscountPoints * orderDetail.Quantity汇总）
    public Double TotalDiscountPoints ;

    //
    // 摘要:
    //     运费
    public Double PostFee ;

    //
    // 摘要:
    //     京东速配运费/第三方运费 取值与第三方运费查询接口
    public Double JDSendPostFee ;

    //
    // 摘要:
    //     运费转换成积分
    public Double PostFeeToBonus ;

    //
    // 摘要:
    //     商品总销售金额((商品总销售金额(TotalPrice) - 退款金额(BackTotalPrice))
    public Double TotalPrice2 ;

    //
    // 摘要:
    //     退单金额(由orderDetail.BackPrice汇总)
    public Double BackTotalPrice ;

    //
    // 摘要:
    //     商品总销售金额3(商品总销售金额2(TotalPrice2) + 运费(PostFee))
    public Double TotalPrice3 ;

    //
    // 摘要:
    //     商品退还积分(由orderDetail.BackPoints汇总)
    public Double BackTotalPoints ;

    //
    // 摘要:
    //     总抵扣积分2(总抵扣积分(TotalPoints) - 总退还积分(BackTotalPoints))
    public Double TotalPoints2 ;

    //
    // 摘要:
    //     总抵扣积分3(总抵扣积分(TotalPoints2) + 运费转换积分(PostFeeToBonus))
    public Double TotalPoints3 ;

    //
    // 摘要:
    //     订单状态
    public Integer OrderStatus ;

    //
    // 摘要:
    //     订单支付状态
    public Integer OrderPayStatus ;

    //
    // 摘要:
    //     物流状态
    public Integer LogisticsStatus ;

    //
    // 摘要:
    //     订单处理状态
    public Integer OrderProcessState ;

    //
    // 摘要:
    //     收货时间
    public String ReceiptTime ;

    //
    // 摘要:
    //     付款时间
    public String PayTime ;
    public LocalDateTime getPayTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(PayTime.replaceAll("T", " ").replaceAll("/","-"), "");
    }

    //
    // 摘要:
    //     发货时间
    public String ShipTime ;

    //
    // 摘要:
    //     创建时间
    public String CreateTime ;

    //
    // 摘要:
    //     支付订单编号
    public String PayOrderID ;

    //
    // 摘要:
    //     第三方单号
    public String TransactionID ;
}
