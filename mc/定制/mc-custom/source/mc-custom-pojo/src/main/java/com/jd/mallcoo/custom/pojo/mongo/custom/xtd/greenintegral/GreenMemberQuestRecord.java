package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-06
 */
@Document(collection = "GreenMemberQuestRecord")
public class GreenMemberQuestRecord extends BaseIDEntity {
    /**
     * 自动化营销规则编号
     */
    @Field(value = "QuestId")
    private long questId;
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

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
    private Long  rewardBonus;
    /**
     * 奖励积分状态
     */
    @Field(value = "RewardBonusStatus")
    private Integer rewardBonusStatus;
    /**
     * 奖励积分备注
     */
    @Field(value = "RewardBonusStatusRemarks")
    private String rewardBonusStatusRemarks;
    /**
     *
     */
    @Field(value = "HasRewardGreenBonus")
    private boolean hasRewardGreenBonus;
    /**
     * 奖励绿心
     */
    @Field(value = "RewardGreenBonus")
    private Long  rewardGreenBonus;
    /**
     * 奖励绿心状态
     */
    @Field(value = "RewardGreenBonusStatus")
    private Integer rewardGreenBonusStatus;
    /**
     * 奖励积分备注
     */
    @Field(value = "RewardGreenBonusStatusRemarks")
    private String rewardGreenBonusStatusRemarks;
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
     * 奖励绿心状态
     */
    @Field(value = "CertificateStatus")
    private Integer certificateStatus;
    /**
     * 奖励积分备注
     */
    @Field(value = "CertificateRemarks")
    private String certificateRemarks;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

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

    public boolean isHasCertificate() {
        return hasCertificate;
    }

    public void setHasCertificate(boolean hasCertificate) {
        this.hasCertificate = hasCertificate;
    }

    public long getQuestId() {
        return questId;
    }

    public void setQuestId(long questId) {
        this.questId = questId;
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

    public String getCertificate() {
        return certificate;
    }

    public void setCertificate(String certificate) {
        this.certificate = certificate;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
