package com.jd.paas.custom.mp.contract.response.dto;

import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.CouponStackTypeEnum;
import com.jd.paas.custom.common.enums.CouponVerificationRuleEnum;
import com.jd.paas.custom.mp.contract.base.BaseDTO;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 17:05
 * @Desc 券核销规则DTO
 */
public class CouponVerificationRuleDto extends BaseDTO {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 券模板ID
     */
    private Long couponTemplateId;

    /**
     * 券模板编号
     */
    private String couponTemplateCode;

    /**
     * 券标题
     */
    private String couponTitle;

    /**
     * 规则类型
     * 1可叠加券，2不可叠加券
     */
    private Integer ruleType;

    /**
     * 规则类型名称
     */
    private String ruleTypeName;

    /**
     * 抵扣条件
     * 例如：满多少元可用
     */
    private String deductionCondition;

    /**
     * 抵扣金额
     */
    private double deductionAmount;

    /**
     * 单笔最多可用张数
     */
    private int maxUsagePerOrder;

    /**
     * 生效时间-开始
     */
    private LocalDateTime effectiveTimeStart;

    /**
     * 生效时间-结束
     */
    private LocalDateTime effectiveTimeEnd;

    /**
     * 规则状态
     * 0待生效、1生效中、2已下架
     */
    private Integer ruleStatus;

    /**
     * 规则状态名称
     */
    private String ruleStatusName;


    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getCouponTemplateId() {
        return couponTemplateId;
    }

    public void setCouponTemplateId(Long couponTemplateId) {
        this.couponTemplateId = couponTemplateId;
    }

    public String getCouponTemplateCode() {
        return couponTemplateCode;
    }

    public void setCouponTemplateCode(String couponTemplateCode) {
        this.couponTemplateCode = couponTemplateCode;
    }

    public String getCouponTitle() {
        return couponTitle;
    }

    public void setCouponTitle(String couponTitle) {
        this.couponTitle = couponTitle;
    }

    public Integer getRuleType() {
        return ruleType;
    }

    public void setRuleType(Integer ruleType) {
        this.ruleType = ruleType;
    }

    public String getRuleTypeName() {
        return CommonEnum.getEnum(ruleType, CouponStackTypeEnum.class).getDesc();
    }

    public void setRuleTypeName(String ruleTypeName) {
        this.ruleTypeName = ruleTypeName;
    }

    public String getDeductionCondition() {
        return deductionCondition;
    }

    public void setDeductionCondition(String deductionCondition) {
        this.deductionCondition = deductionCondition;
    }

    public double getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(double deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public int getMaxUsagePerOrder() {
        return maxUsagePerOrder;
    }

    public void setMaxUsagePerOrder(int maxUsagePerOrder) {
        this.maxUsagePerOrder = maxUsagePerOrder;
    }

    public LocalDateTime getEffectiveTimeStart() {
        return effectiveTimeStart;
    }

    public void setEffectiveTimeStart(LocalDateTime effectiveTimeStart) {
        this.effectiveTimeStart = effectiveTimeStart;
    }

    public LocalDateTime getEffectiveTimeEnd() {
        return effectiveTimeEnd;
    }

    public void setEffectiveTimeEnd(LocalDateTime effectiveTimeEnd) {
        this.effectiveTimeEnd = effectiveTimeEnd;
    }

    public Integer getRuleStatus() {
        return ruleStatus;
    }

    public void setRuleStatus(Integer ruleStatus) {
        this.ruleStatus = ruleStatus;
    }

    public String getRuleStatusName() {
        return CommonEnum.getEnum(ruleStatus,CouponVerificationRuleEnum.class).getDesc();
    }

    public void setRuleStatusName(String ruleStatusName) {
        this.ruleStatusName = ruleStatusName;
    }
}
