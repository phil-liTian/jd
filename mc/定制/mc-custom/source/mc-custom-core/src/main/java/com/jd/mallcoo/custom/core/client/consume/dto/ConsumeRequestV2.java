package com.jd.mallcoo.custom.core.client.consume.dto;

import java.time.LocalDateTime;
import java.util.List;

public class ConsumeRequestV2 {
    //
    // 摘要:
    //     业务关联单号
    public String RefID ;

    //
    // 摘要:
    //     应用渠道ID
    public String AppChannelID ;

    //
    // 摘要:
    //     应用渠道名称
    public String AppChannelName ;

    //
    // 摘要:
    //     业务来源ID{开放平台：1}
    public int BusinessSourceID ;

    //
    // 摘要:
    //     业务来源自定义数据
    public String BusinessSourceData ;

    //
    // 摘要:
    //     商场ID
    public Long MallID ;

    //
    // 摘要:
    //     用户ID
    public Long UserID ;

    //
    // 摘要:
    //     商户ID
    public Long ShopID ;

    //
    // 摘要:
    //     第三方商户编号
    public String ShopCode ;

    //
    // 摘要:
    //     应付金额
    public Double PayAmount ;

    //
    // 摘要:
    //     交易流水号
    public String TradeSerialNo ;

    //
    // 摘要:
    //     交易单号
    public String TradeNO ;

    //
    // 摘要:
    //     设备ID
    public String DeviceID ;

    //
    // 摘要:
    //     交易时间
    public LocalDateTime TradeTime ;

    //
    // 摘要:
    //     是否整单
    public Boolean IsComplate ;

    //
    // 摘要:
    //     渠道（1：平安付线上支付，2：pos，3：猫酷Pos盒子，4：CRM后台，5：口碑线上支付，6：线下CRM）
    public int Channel ;

    //
    // 摘要:
    //     积分渠道
    public Integer BonusChannel ;

    //
    // 摘要:
    //     描述
    public String Desc ;

    //
    // 摘要:
    //     预留拓展字段
    public String Other ;

    //
    // 摘要:
    //     操作人ID
    public Long OpreateUserID ;

    //
    // 摘要:
    //     操作人UserName
    public String OpreateUserName ;

    //
    // 摘要:
    //     订单总金额=应付金额+优惠金额
    public Double TotalAmount ;

    //
    // 摘要:
    //     优惠金额
    public Double PromotionAmount ;

    //
    // 摘要:
    //     订单优惠list
    public List<ConsumePromotion> ConsumePromotionList ;

    //
    // 摘要:
    //     付费明细
    public List<ConsumePay> ConsumePayList ;

    //
    // 摘要:
    //     Sku 明细
    public List<ConsumeSku> ConsumeSkuList ;

    //
    // 摘要:
    //     支付方式
    public Integer PayType ;

    //
    // 摘要:
    //     消费小票图片集合
    public List<String> ConsumePhotoList ;
}
