package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 退款单
 */
@Data
@Document(collection = "PromotionRefundOrder")
public class PromotionRefundOrder implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 订单ID
     */
    @Field("OrderID")
    private Long orderID;

    /**
     * 订单号
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 退单号
     */
    @Field("RefundOrderNo")
    private String refundOrderNo;

    /**
     * 是否仅退库存
     */
    @Field("IsRefundStock")
    private Boolean isRefundStock;

    /**
     * 支付中心退单号
     */
    @Field("PayCenterRefundOrderID")
    private String payCenterRefundOrderID;

    /**
     * 活动ID
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 活动名称
     */
    @Field("PromotionName")
    private String promotionName;

    /**
     * 场次ID
     */
    @Field("SessionID")
    private Long sessionID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 用户名
     */
    @Field("UserName")
    private String userName;

    /**
     * 用户手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 积分
     */
    @Field("Bonus")
    private Double bonus;

    /**
     * 金额
     */
    @Field("Amount")
    private BigDecimal amount;

    /**
     * 支付类型
     */
    @Field("PayType")
    private Integer payType;

    /**
     * 退单状态
     */
    @Field("RefundOrderStatus")
    private Integer refundOrderStatus;

    /**
     * 退款状态
     */
    @Field("RefundStatus")
    private Integer refundStatus;

    /**
     * 积分状态
     */
    @Field("BonusStatus")
    private Integer bonusStatus;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 退款时间
     */
    @Field("RefundTime")
    private LocalDateTime refundTime;

    /**
     * 自动退款时间
     */
    @Field("AutoRefundTime")
    private LocalDateTime autoRefundTime;

    /**
     * 退款原因
     */
    @Field("Reason")
    private String reason;

    /**
     * 是否可以重试
     */
    @Field("IsRepeat")
    private Boolean isRepeat;

    /**
     * 修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 退款审核通过时间
     */
    @Field("RefundAuditPassTime")
    private LocalDateTime refundAuditPassTime;

    /**
     * 退款完成时间
     */
    @Field("RefundComplateTime")
    private LocalDateTime refundComplateTime;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 是否商户创建
     */
    @Field("IsMerchantCreation")
    private Boolean isMerchantCreation;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 商户名称
     */
    @Field("ShopName")
    private String shopName;
}