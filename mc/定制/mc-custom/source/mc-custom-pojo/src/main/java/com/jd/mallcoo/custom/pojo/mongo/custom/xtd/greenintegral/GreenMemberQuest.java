package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-05
 */
@Document(collection = "GreenMemberQuest")
public class GreenMemberQuest extends BaseMallIdEntity {
    /**
     * 自动化营销规则编号
     */
    @Field(value = "PlanId")
    private long planId;
    /**
     * 规则名称
     */
    @Field(value = "PlanName")
    private String planName;

    /**
     *是否奖励积分
     */
    @Field(value = "HasRewardBonus")
    private boolean hasRewardBonus;
    /**
     * 奖励积分数
     */
    @Field(value = "RewardBonus")
    private long  rewardBonus;
    /**
     *
     */
    @Field(value = "HasRewardGreenBonus")
    private boolean hasRewardGreenBonus;
    /**
     * 奖励积分数
     */
    @Field(value = "RewardGreenBonus")
    private long  rewardGreenBonus;
    /**
     *是否发送证书
     */
    @Field(value = "HasCertificate")
    private boolean hasCertificate;
    /**
     * 证书
     */
    @Field(value = "Certificate")
    private String certificate;
    /**
     * 奖励次数
     */
    @Field(value = "RewardNumber")
    private long rewardNumber;
    /**
     * 状态
     */
    @Field(value = "Status")
    private int status;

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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public long getPlanId() {
        return planId;
    }

    public void setPlanId(long planId) {
        this.planId = planId;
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

    public String getPlanName() {
        return planName;
    }

    public void setPlanName(String planName) {
        this.planName = planName;
    }
}
