package com.jd.mallcoo.custom.pojo.mongo.custom.xjzx;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 新嘉中心 - 扫码升级二维码记录/参与记录
 */
@Document(collection = "XJZXQRUpgradeRecord")
public class XJZXQRUpgradeRecord extends BaseMallIdEntity {

    /**
     * 关联的活动配置ID
     */
    @Field("ConfigID")
    private long configID;

    /**
     * 唯一验证码(8位随机字符)
     */
    @Field("VCode")
    private String vCode;

    /**
     * 盐值(安全冗余)
     */
    @Field("Salt1")
    private String salt1;

    /**
     * 是否已使用
     */
    @Field("IsUse")
    private boolean isUse;

    /**
     * 使用者用户ID
     */
    @Field("UserId")
    private long userId;

    /**
     * 使用者手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 使用者会员卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 使用/领取时间
     */
    @Field("RewardTime")
    private LocalDateTime rewardTime;

    /**
     * 升级前卡等级名称
     */
    @Field("CardTypeNameBefore")
    private String cardTypeNameBefore;

    /**
     * 升级前卡等级ID
     */
    @Field("CardTypeIdBefore")
    private Integer cardTypeIdBefore;

    /**
     * 升级后卡等级名称
     */
    @Field("CardTypeNameAfter")
    private String cardTypeNameAfter;

    /**
     * 升级后卡等级ID
     */
    @Field("CardTypeIdAfter")
    private Long cardTypeIdAfter;

    /**
     * 升级前用户卡等级 Level（数值，0~20）
     */
    @Field("CardLevelBefore")
    private Integer cardLevelBefore;

    /**
     * 目标卡等级 Level（数值，0~20），与 XJZXQRUpgradeConfig.TargetCardTypeLevel 对应
     */
    @Field("TargetCardLevel")
    private Integer targetCardLevel;

    /**
     * 升级状态：1=待升级（用户未开卡），2=已升级，3=无需升级（用户卡级 ≥ 目标卡级）
     */
    @Field("UpgradeStatus")
    private Integer upgradeStatus;

    /**
     * 是否新开卡用户
     */
    @Field("IsNewCard")
    private boolean isNewCard;

    /**
     * 加积分状态：-1=无积分 0=待加积分，1=已加积分，2=加积分失败
     */
    @Field("PointStatus")
    private Integer pointStatus;

    /**
     * 赠送的积分值
     */
    @Field("PointValue")
    private Integer pointValue;

    /**
     * 增加积分操作的唯一值（用于幂等控制，例如 OutTradeNo / 业务流水号）
     */
    @Field("PointOperateNo")
    private String pointOperateNo;

    public long getConfigID() {
        return configID;
    }

    public void setConfigID(long configID) {
        this.configID = configID;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public String getSalt1() {
        return salt1;
    }

    public void setSalt1(String salt1) {
        this.salt1 = salt1;
    }

    public boolean isUse() {
        return isUse;
    }

    public void setUse(boolean use) {
        isUse = use;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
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

    public LocalDateTime getRewardTime() {
        return rewardTime;
    }

    public void setRewardTime(LocalDateTime rewardTime) {
        this.rewardTime = rewardTime;
    }

    public String getCardTypeNameBefore() {
        return cardTypeNameBefore;
    }

    public void setCardTypeNameBefore(String cardTypeNameBefore) {
        this.cardTypeNameBefore = cardTypeNameBefore;
    }

    public Integer getCardTypeIdBefore() {
        return cardTypeIdBefore;
    }

    public void setCardTypeIdBefore(Integer cardTypeIdBefore) {
        this.cardTypeIdBefore = cardTypeIdBefore;
    }

    public String getCardTypeNameAfter() {
        return cardTypeNameAfter;
    }

    public void setCardTypeNameAfter(String cardTypeNameAfter) {
        this.cardTypeNameAfter = cardTypeNameAfter;
    }

    public Long getCardTypeIdAfter() {
        return cardTypeIdAfter;
    }

    public void setCardTypeIdAfter(Long cardTypeIdAfter) {
        this.cardTypeIdAfter = cardTypeIdAfter;
    }

    public Integer getCardLevelBefore() {
        return cardLevelBefore;
    }

    public void setCardLevelBefore(Integer cardLevelBefore) {
        this.cardLevelBefore = cardLevelBefore;
    }

    public Integer getTargetCardLevel() {
        return targetCardLevel;
    }

    public void setTargetCardLevel(Integer targetCardLevel) {
        this.targetCardLevel = targetCardLevel;
    }

    public Integer getUpgradeStatus() {
        return upgradeStatus;
    }

    public void setUpgradeStatus(Integer upgradeStatus) {
        this.upgradeStatus = upgradeStatus;
    }

    public boolean isNewCard() {
        return isNewCard;
    }

    public void setNewCard(boolean newCard) {
        isNewCard = newCard;
    }

    public Integer getPointStatus() {
        return pointStatus;
    }

    public void setPointStatus(Integer pointStatus) {
        this.pointStatus = pointStatus;
    }

    public Integer getPointValue() {
        return pointValue;
    }

    public void setPointValue(Integer pointValue) {
        this.pointValue = pointValue;
    }

    public String getPointOperateNo() {
        return pointOperateNo;
    }

    public void setPointOperateNo(String pointOperateNo) {
        this.pointOperateNo = pointOperateNo;
    }
}