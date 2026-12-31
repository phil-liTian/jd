package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 活动报名记录
 */
@Data
@Document(collection = "PromotionSign")
public class PromotionSign implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 所在商城ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 活动ID
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 活动参与人ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 活动名称
     */
    @Field("PromotionName")
    private String promotionName;

    /**
     * 报名人手机
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 报名会员卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 报名人姓名
     */
    @Field("UserName")
    private String userName;

    /**
     * 报名人头像
     */
    @Field("Avatar")
    private String avatar;

    /**
     * 报名时间
     */
    @Field("SignTime")
    private LocalDateTime signTime;

    /**
     * 是否已推送（是否已经推送过消息）
     */
    @Field("IsPush")
    private Boolean isPush;

    /**
     * 报名审核状态（null表示不需要审核）
     * <p>枚举类型: AuditStatus</p>
     */
    @Field("AuditStatus")
    private Integer auditStatus;

    /**
     * 报名审核时间
     */
    @Field("AuditTime")
    private LocalDateTime auditTime;

    /**
     * 报名审核操作人ID
     */
    @Field("AuditOperatorID")
    private Long auditOperatorID;

    /**
     * 报名审核操作人
     */
    @Field("AuditOperator")
    private String auditOperator;

    /**
     * 是否是自动审核的
     */
    @Field("IsAutoCheck")
    private Boolean isAutoCheck;

    /**
     * 报名入场券是否已核销
     */
    @Field("IsConsumed")
    private Boolean isConsumed;

    /**
     * 报名入场券核销时间
     */
    @Field("ConsumeTime")
    private LocalDateTime consumeTime;

    /**
     * 报名入场券核销操作人ID （一般是来自cmsuser表）
     */
    @Field("ConsumeOperatorID")
    private Long consumeOperatorID;

    /**
     * 报名入场券核销操作人
     */
    @Field("ConsumeOperator")
    private String consumeOperator;

    /**
     * 报名成功后领取的券ID（若没有成功则为0）
     */
    @Field("CouponID")
    private Long couponID;

    /**
     * 集团券码
     */
    @Field("Vcode")
    private String vcode;

    /**
     * 状态
     * 删除|-1          是已经被服务处理掉的有问题的报名单
     * 冻结或禁用|0     是有问题的报名单，等待被后台服务处理
     * 正常或启用|1     是正常且提交成功的报名单
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 扣减的积分值（正数）
     * 若此值为0则表示没有扣除过积分
     */
    @Field("DeductionBonus")
    private Double deductionBonus;

    /**
     * 唯一标识（GUID）（积分操作和发券操作的唯一单号, 只允许单次操作积分和发券）
     */
    @Field("IdentityID")
    private String identityID;

    /**
     * 报名字段值
     */
    @Field("PSingleFieldValueList")
    private List<PromotionSignFieldValue> pSingleFieldValueList;

    /**
     * 是否是多场次
     */
    @Field("IsMultiSession")
    private Boolean isMultiSession;

    /**
     * 场次类型 1|单场次 2|多场次 3|周期场次
     * <p>枚举类型: PromotionSessionType</p>
     */
    @Field("SessionType")
    private Integer sessionType;

    /**
     * 场次开始时间,年月日时分（多场次的情况下）
     */
    @Field("SessionStartTime")
    private LocalDateTime sessionStartTime;

    /**
     * 场次结束时间,年月日时分（多场次的情况下）
     */
    @Field("SessionEndTime")
    private LocalDateTime sessionEndTime;

    /**
     * 场次ID
     */
    @Field("SessionID")
    private Long sessionID;

    /**
     * 1：老版本；2：新版本
     */
    @Field("Version")
    private Integer version;

    /**
     * 是否无效(false:有效;true:无效)
     */
    @Field("IsInValidate")
    private Boolean isInValidate;

    /**
     * 编辑时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 报名来源
     * <p>枚举类型: SignSource</p>
     */
    @Field("SignSource")
    private Integer signSource;

    /**
     * 1.猫酷券系统  2.集团券系统(印力券)
     */
    @Field("CouponSysType")
    private Integer couponSysType;

    /**
     * 是否付费会员报名
     */
    @Field("IsSvip")
    private Boolean isSvip;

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
     * 获取券ID（兼容方法）
     * @return 券ID
     */
    public Long getCouponId() {
        return this.couponID;
    }

    public PromotionSign() {
        this.isAutoCheck = false;
        this.couponSysType = 1;
    }
}
