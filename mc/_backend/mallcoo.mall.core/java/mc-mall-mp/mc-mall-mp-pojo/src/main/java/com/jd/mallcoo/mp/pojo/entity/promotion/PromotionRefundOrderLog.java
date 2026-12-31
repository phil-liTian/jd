package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 退款单日志
 */
@Data
@Document(collection = "PromotionRefundOrderLog")
public class PromotionRefundOrderLog implements IEntity<String> {

    /**
     * 自增主键
     */
    @Id
    private String id;

    /**
     * 退款单ID
     */
    @Field("RefundOrderID")
    private Long refundOrderID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 退单号
     */
    @Field("RefundOrderNo")
    private String refundOrderNo;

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
     * 退单状态旧
     */
    @Field("RefundOrderStatusOld")
    private Integer refundOrderStatusOld;

    /**
     * 退单状态新
     */
    @Field("RefundOrderStatusNew")
    private Integer refundOrderStatusNew;

    /**
     * 退款状态旧
     */
    @Field("RefundStatusOld")
    private Integer refundStatusOld;

    /**
     * 退款状态新
     */
    @Field("RefundStatusNew")
    private Integer refundStatusNew;

    /**
     * 积分状态旧
     */
    @Field("BonusStatusOld")
    private Integer bonusStatusOld;

    /**
     * 积分状态新
     */
    @Field("BonusStatusNew")
    private Integer bonusStatusNew;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 描述
     */
    @Field("OperateDesc")
    private String operateDesc;
}