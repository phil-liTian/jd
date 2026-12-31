package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 活动订单实体
 */
@Data
@Document(collection = "PromotionOrder")
public class PromotionOrder implements IAutoIncr<Long> {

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
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 订单号
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 报名表ID
     */
    @Field("SignID")
    private Long signID;

    /**
     * 支付中心订单ID
     */
    @Field("PayCenterOrderID")
    private String payCenterOrderID;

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
     * 订单积分
     */
    @Field("Bonus")
    private Double bonus;

    /**
     * 优惠积分
     */
    @Field("BenefitBouns")
    private Double benefitBouns;

    /**
     * 订单金额
     */
    @Field("Amount")
    private BigDecimal amount;

    /**
     * 实际支付金额
     */
    @Field("ActualPayAmount")
    private BigDecimal actualPayAmount;

    /**
     * 优惠金额
     */
    @Field("BenefitAmout")
    private BigDecimal benefitAmout;

    /**
     * 优惠核心抵扣字段
     */
    @Field("OrderRecord")
    private String orderRecord;

    /**
     * 优惠核心【券码】
     */
    @Field("OrderRightsID")
    private String orderRightsID;

    /**
     * 支付类型
     * <p>枚举类型: PromotionPayType</p>
     */
    @Field("PayType")
    private Integer payType;

    /**
     * 支付渠道
     * <p>枚举类型: PayType</p>
     */
    @Field("PayChannel")
    private Integer payChannel;

    /**
     * 订单状态
     * <p>枚举类型: PromotionOrderStatus</p>
     */
    @Field("OrderStatus")
    private Integer orderStatus;

    /**
     * 支付状态
     * <p>枚举类型: PromotionPayState</p>
     */
    @Field("PayStatus")
    private Integer payStatus;

    /**
     * 积分状态
     * <p>枚举类型: PromotionBonusStatus</p>
     */
    @Field("BonusStatus")
    private Integer bonusStatus;

    /**
     * 发券状态
     * <p>枚举类型: PromotionCouponStatus</p>
     */
    @Field("CouponStatus")
    private Integer couponStatus;

    /**
     * 报名状态
     * <p>枚举类型: PromotionSignStatus</p>
     */
    @Field("SignStatus")
    private Integer signStatus;

    /**
     * 是否已经报名[报名成功记为成功，退款不更改状态]
     */
    @Field("IsSign")
    private Boolean isSign;

    /**
     * 数据来源[]
     */
    @Field("DataSource")
    private Integer dataSource;

    /**
     * 运行状态[0:初始；1:处理中；]
     */
    @Field("RunStatus")
    private Integer runStatus;

    /**
     * 未支付手动取消
     */
    @Field("IsNotPayToCancel")
    private Boolean isNotPayToCancel;

    /**
     * 待审核手动取消
     */
    @Field("IsUnAuditedToCancel")
    private Boolean isUnAuditedToCancel;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 支付时间
     */
    @Field("PayTime")
    private LocalDateTime payTime;

    /**
     * 过期时间（支付时才有过期时间，15分钟+10秒）
     */
    @Field("ExpireTime")
    private LocalDateTime expireTime;

    /**
     * 退款时间
     */
    @Field("RefundTime")
    private LocalDateTime refundTime;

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
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 是否付费会员订单
     */
    @Field("IsSvip")
    private Boolean isSvip;

    /**
     * 父类订单号
     */
    @Field("ParentOrderNo")
    private String parentOrderNo;

    /**
     * 场次集合
     */
    @Field("SignSessions")
    private List<SignSession> signSessions;

    /**
     * 是否父类订单【1、是】
     */
    @Field("IsParentOrder")
    private Integer isParentOrder;

    /**
     * 是否展示【2、不展示，父类订单被拆单后不展示】
     */
    @Field("IsShow")
    private Integer isShow;

    /**
     * 报名记录ID集合
     */
    @Field("SignIDList")
    private List<Long> signIDList;

    /**
     * 唯一ID 用于退优惠核心资格
     */
    @Field("SerialNo")
    private String serialNo;

    /**
     * 核销ID 用于退
     */
    @Field("RightsID")
    private String rightsID;

    /**
     * 退款状态
     * <p>枚举类型: PromotionRefundStatus</p>
     */
    @Field("RefundStatus")
    private Integer refundStatus;

    /**
     * 是否退款驳回
     */
    @Field("IsRefundRejection")
    private Boolean isRefundRejection;

    /**
     * 退款驳回理由
     */
    @Field("RefundReason")
    private String refundReason;

    /**
     * 退款关联任务编号
     */
    @Field("RefundTaskNo")
    private String refundTaskNo;

    /**
     * 是否自动审核
     */
    @Field("IsAutoPassAudit")
    private Boolean isAutoPassAudit;

    /**
     * 自动审核通过截止时间
     */
    @Field("AutoAuditEndTime")
    private LocalDateTime autoAuditEndTime;

    /**
     * 版本
     */
    @Field("Version")
    private Integer version;

    /**
     * 申请退款的退款时间
     */
    @Field("RefundEndTime")
    private LocalDateTime refundEndTime;

    /**
     * 报名审核通过时间
     */
    @Field("SignAuditPassTime")
    private LocalDateTime signAuditPassTime;

    /**
     * 活动是否支持退款
     */
    @Field("IsSupportRefund")
    private Boolean isSupportRefund;

    /**
     * 报名是否需要费用
     */
    @Field("IsNeedFee")
    private Boolean isNeedFee;

    /**
     * 是否需要审核
     */
    @Field("IsAudit")
    private Boolean isAudit;

    /**
     * 自动不通过时间
     */
    @Field("NoPassTime")
    private LocalDateTime noPassTime;

    /**
     * 退款申请时间【支持退款】
     */
    @Field("RefundApplyTime")
    private LocalDateTime refundApplyTime;

    /**
     * 退款完成时间【支持退款】
     */
    @Field("RefundComplateTime")
    private LocalDateTime refundComplateTime;

    /**
     * 是否授权[默认未授权]
     */
    @Field("IsEmpower")
    private Boolean isEmpower;

    /**
     * 授权ID
     */
    @Field("AuthApplyID")
    private String authApplyID;

    /**
     * 真实姓名
     */
    @Field("RealNameList")
    private List<ActivityRealName> realNameList;

    /**
     * 真实姓名
     */
    @Field("RealName")
    private String realName;

    /**
     * 身份证号
     */
    @Field("IDCard")
    private String idCard;

    /**
     * 取消次数[更改规则]
     */
    @Field("CancelQuantity")
    private Integer cancelQuantity;

    /**
     * 是否使用优惠
     */
    @Field("IsUseDiscount")
    private Boolean isUseDiscount;

    /**
     * 参数
     */
    @Field("BusinessTaskID")
    private String businessTaskID;

    /**
     * 分享人ID
     */
    @Field("BusinessShareID")
    private Long businessShareID;

    /**
     * 交易完成时间
     */
    @Field("DealComplateTime")
    private LocalDateTime dealComplateTime;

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

    /**
     * 是否支持过期自动退
     */
    @Field("IsAutoExpiredRefund")
    private Boolean isAutoExpiredRefund;

    /**
     * 自动过期退款时间
     */
    @Field("AutoExpiredTime")
    private LocalDateTime autoExpiredTime;

    /**
     * 自动过期退款状态【0、未处理；1、处理中；2、已处理】
     */
    @Field("AutoExpiredStatus")
    private Integer autoExpiredStatus;

    /**
     * 报名入场券是否已核销
     */
    @Field("IsConsumed")
    private Boolean isConsumed;

    /**
     * 审核驳回原因【审核驳回时赋值】
     */
    @Field("AuditRefundRemark")
    private String auditRefundRemark;

    public PromotionOrder() {
        this.runStatus = 0;
        this.isShow = 1;
    }

    // Explicit getter/setter methods for compatibility
    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getMallId() {
        return mallID;
    }

    public void setMallId(Long mallID) {
        this.mallID = mallID;
    }

    public Long getSignID() {
        return signID;
    }

    public void setSignID(Long signID) {
        this.signID = signID;
    }

    public Long getSignId() {
        return signID;
    }

    public void setSignId(Long signID) {
        this.signID = signID;
    }

    public String getPayCenterOrderID() {
        return payCenterOrderID;
    }

    public void setPayCenterOrderID(String payCenterOrderID) {
        this.payCenterOrderID = payCenterOrderID;
    }

    public String getPayCenterOrderId() {
        return payCenterOrderID;
    }

    public void setPayCenterOrderId(String payCenterOrderID) {
        this.payCenterOrderID = payCenterOrderID;
    }

    public Long getPromotionID() {
        return promotionID;
    }

    public void setPromotionID(Long promotionID) {
        this.promotionID = promotionID;
    }

    public Long getPromotionId() {
        return promotionID;
    }

    public void setPromotionId(Long promotionID) {
        this.promotionID = promotionID;
    }

    public Long getSessionID() {
        return sessionID;
    }

    public void setSessionID(Long sessionID) {
        this.sessionID = sessionID;
    }

    public Long getSessionId() {
        return sessionID;
    }

    public void setSessionId(Long sessionID) {
        this.sessionID = sessionID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public Long getUserId() {
        return userID;
    }

    public void setUserId(Long userID) {
        this.userID = userID;
    }
}

/**
 * 真实姓名
 */
@Data
class ActivityRealName {

    /**
     * 场次ID
     */
    @Field("SessionID")
    private Long sessionID;

    /**
     * 真实姓名
     */
    @Field("RealName")
    private String realName;

    /**
     * 身份证号
     */
    @Field("IDCard")
    private String idCard;
}

/**
 * 报名场次 针对单用户报名多场次多人次
 */
@Data
class SignSession {

    /**
     * 场次ID
     */
    @Field("SessionID")
    private Long sessionID;

    /**
     * 报名次数
     */
    @Field("Count")
    private Integer count;
}
