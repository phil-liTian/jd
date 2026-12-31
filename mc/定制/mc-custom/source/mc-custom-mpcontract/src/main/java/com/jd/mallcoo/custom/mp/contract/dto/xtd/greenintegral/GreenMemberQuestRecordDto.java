package com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-07
 */
public class GreenMemberQuestRecordDto {
    /**
     * 自动化营销规则编号
     */
    @JsonProperty(value = "QuestId")
    private long questId;
    /**
     * 用户ID
     */
    @JsonProperty(value = "UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private String mobile;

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
    private Long  rewardBonus;
    /**
     * 奖励积分状态
     */
    @JsonProperty(value = "RewardBonusStatus")
    private Integer rewardBonusStatus;
    /**
     * 奖励积分备注
     */
    @JsonProperty(value = "RewardBonusStatusRemarks")
    private String rewardBonusStatusRemarks;
    /**
     *
     */
    @JsonProperty(value = "HasRewardGreenBonus")
    private boolean hasRewardGreenBonus;
    /**
     * 奖励绿心
     */
    @JsonProperty(value = "RewardGreenBonus")
    private Long  rewardGreenBonus;
    /**
     * 奖励绿心状态
     */
    @JsonProperty(value = "RewardGreenBonusStatus")
    private Integer rewardGreenBonusStatus;
    /**
     * 奖励积分备注
     */
    @JsonProperty(value = "RewardGreenBonusStatusRemarks")
    private String rewardGreenBonusStatusRemarks;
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
     * 奖励绿心状态
     */
    @JsonProperty(value = "CertificateStatus")
    private Integer certificateStatus;
    /**
     * 奖励积分备注
     */
    @JsonProperty(value = "CertificateRemarks")
    private String certificateRemarks;

    public long getQuestId() {
        return questId;
    }

    public void setQuestId(long questId) {
        this.questId = questId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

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

    public boolean isHasRewardBonus() {
        return hasRewardBonus;
    }

    public void setHasRewardBonus(boolean hasRewardBonus) {
        this.hasRewardBonus = hasRewardBonus;
    }

    public Long getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(Long rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    public Integer getRewardBonusStatus() {
        return rewardBonusStatus;
    }

    public void setRewardBonusStatus(Integer rewardBonusStatus) {
        this.rewardBonusStatus = rewardBonusStatus;
    }

    public String getRewardBonusStatusRemarks() {
        return rewardBonusStatusRemarks;
    }

    public void setRewardBonusStatusRemarks(String rewardBonusStatusRemarks) {
        this.rewardBonusStatusRemarks = rewardBonusStatusRemarks;
    }

    public boolean isHasRewardGreenBonus() {
        return hasRewardGreenBonus;
    }

    public void setHasRewardGreenBonus(boolean hasRewardGreenBonus) {
        this.hasRewardGreenBonus = hasRewardGreenBonus;
    }

    public Long getRewardGreenBonus() {
        return rewardGreenBonus;
    }

    public void setRewardGreenBonus(Long rewardGreenBonus) {
        this.rewardGreenBonus = rewardGreenBonus;
    }

    public Integer getRewardGreenBonusStatus() {
        return rewardGreenBonusStatus;
    }

    public void setRewardGreenBonusStatus(Integer rewardGreenBonusStatus) {
        this.rewardGreenBonusStatus = rewardGreenBonusStatus;
    }

    public String getRewardGreenBonusStatusRemarks() {
        return rewardGreenBonusStatusRemarks;
    }

    public void setRewardGreenBonusStatusRemarks(String rewardGreenBonusStatusRemarks) {
        this.rewardGreenBonusStatusRemarks = rewardGreenBonusStatusRemarks;
    }

    public boolean isHasCertificate() {
        return hasCertificate;
    }

    public void setHasCertificate(boolean hasCertificate) {
        this.hasCertificate = hasCertificate;
    }

    public String getCertificate() {
        return certificate;
    }

    public void setCertificate(String certificate) {
        this.certificate = certificate;
    }

    public Integer getCertificateStatus() {
        return certificateStatus;
    }

    public void setCertificateStatus(Integer certificateStatus) {
        this.certificateStatus = certificateStatus;
    }

    public String getCertificateRemarks() {
        return certificateRemarks;
    }

    public void setCertificateRemarks(String certificateRemarks) {
        this.certificateRemarks = certificateRemarks;
    }
}
