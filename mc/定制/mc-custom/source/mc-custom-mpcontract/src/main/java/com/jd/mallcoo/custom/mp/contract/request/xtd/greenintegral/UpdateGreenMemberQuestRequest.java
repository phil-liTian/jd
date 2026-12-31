package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-09-05
 */
public class UpdateGreenMemberQuestRequest extends BaseMallIDRequest {
    @JsonProperty(value = "ID")
    private long id;
    /**
     * 自动化营销规则编号
     */
    @JsonProperty(value = "PlanId")
    private long planId;
    /**
     * 规则名称
     */
    @JsonProperty(value = "PlanName")
    private String planName;

    /**
     *是否奖励积分
     */
    @JsonProperty(value = "HasRewardBonus")
    private boolean hasRewardBonus;
    /**
     * 奖励积分数
     */
    @JsonProperty(value = "RewardBonus")
    private long  rewardBonus;
    /**
     *
     */
    @JsonProperty(value = "HasRewardGreenBonus")
    private boolean hasRewardGreenBonus;
    /**
     * 奖励积分数
     */
    @JsonProperty(value = "RewardGreenBonus")
    private long  rewardGreenBonus;

    /**
     *是否发送证书
     */
    @JsonProperty(value = "HasCertificate")
    private boolean hasCertificate;

    /**
     * 证书
     */
    @JsonProperty(value = "Certificate")
    private String certificate;
    /**
     * 奖励次数
     */
    @JsonProperty(value = "RewardNumber")
    private long rewardNumber;

    public long getPlanId() {
        return planId;
    }

    public void setPlanId(long planId) {
        this.planId = planId;
    }

    public String getPlanName() {
        return planName;
    }

    public void setPlanName(String planName) {
        this.planName = planName;
    }

    public boolean isHasCertificate() {
        return hasCertificate;
    }

    public void setHasCertificate(boolean hasCertificate) {
        this.hasCertificate = hasCertificate;
    }

    public long getRewardNumber() {
        return rewardNumber;
    }

    public void setRewardNumber(long rewardNumber) {
        this.rewardNumber = rewardNumber;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public boolean isHasRewardBonus() {
        return hasRewardBonus;
    }

    public void setHasRewardBonus(boolean hasRewardBonus) {
        this.hasRewardBonus = hasRewardBonus;
    }

    public long getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(long rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    public boolean isHasRewardGreenBonus() {
        return hasRewardGreenBonus;
    }

    public void setHasRewardGreenBonus(boolean hasRewardGreenBonus) {
        this.hasRewardGreenBonus = hasRewardGreenBonus;
    }

    public long getRewardGreenBonus() {
        return rewardGreenBonus;
    }

    public void setRewardGreenBonus(long rewardGreenBonus) {
        this.rewardGreenBonus = rewardGreenBonus;
    }

    public String getCertificate() {
        return certificate;
    }

    public void setCertificate(String certificate) {
        this.certificate = certificate;
    }
}
