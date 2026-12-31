package com.jd.mallcoo.custom.pojo.mongo.custom.jdtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 京东Plus卡级调整日志
 *
 * @author qianbingshun
 * @date 2026-06-22
 */
@Document(collection = "JdCardLevelLog")
public class JdCardLevelLog extends BaseIDEntity {

    /**
     * 用户ID
     */
    @Field("UserId")
    private Long userId;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 调整前卡级ID
     */
    @Field("BeforeCardTypeId")
    private Long beforeCardTypeId;

    /**
     * 调整前卡级名称
     */
    @Field("BeforeCardTitle")
    private String beforeCardTitle;

    /**
     * 调整后卡级ID
     */
    @Field("AfterCardTypeId")
    private Long afterCardTypeId;

    /**
     * 调整后卡级名称
     */
    @Field("AfterCardTitle")
    private String afterCardTitle;

    /**
     * 是否为Plus会员
     */
    @Field("IsPlusMember")
    private Boolean isPlusMember;

    /**
     * 操作类型：1-开卡升级 2-登录升级 3-登录降级
     */
    @Field("OperateType")
    private Integer operateType;

    /**
     * 操作结果：1-成功 0-失败
     */
    @Field("OperateResult")
    private Integer operateResult;

    /**
     * 失败原因
     */
    @Field("FailReason")
    private String failReason;

    /**
     * 触发来源：openCard-开绑卡 login-用户登录
     */
    @Field("TriggerSource")
    private String triggerSource;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getBeforeCardTypeId() {
        return beforeCardTypeId;
    }

    public void setBeforeCardTypeId(Long beforeCardTypeId) {
        this.beforeCardTypeId = beforeCardTypeId;
    }

    public String getBeforeCardTitle() {
        return beforeCardTitle;
    }

    public void setBeforeCardTitle(String beforeCardTitle) {
        this.beforeCardTitle = beforeCardTitle;
    }

    public Long getAfterCardTypeId() {
        return afterCardTypeId;
    }

    public void setAfterCardTypeId(Long afterCardTypeId) {
        this.afterCardTypeId = afterCardTypeId;
    }

    public String getAfterCardTitle() {
        return afterCardTitle;
    }

    public void setAfterCardTitle(String afterCardTitle) {
        this.afterCardTitle = afterCardTitle;
    }

    public Boolean getIsPlusMember() {
        return isPlusMember;
    }

    public void setIsPlusMember(Boolean isPlusMember) {
        this.isPlusMember = isPlusMember;
    }

    public Integer getOperateType() {
        return operateType;
    }

    public void setOperateType(Integer operateType) {
        this.operateType = operateType;
    }

    public Integer getOperateResult() {
        return operateResult;
    }

    public void setOperateResult(Integer operateResult) {
        this.operateResult = operateResult;
    }

    public String getFailReason() {
        return failReason;
    }

    public void setFailReason(String failReason) {
        this.failReason = failReason;
    }

    public String getTriggerSource() {
        return triggerSource;
    }

    public void setTriggerSource(String triggerSource) {
        this.triggerSource = triggerSource;
    }
}
