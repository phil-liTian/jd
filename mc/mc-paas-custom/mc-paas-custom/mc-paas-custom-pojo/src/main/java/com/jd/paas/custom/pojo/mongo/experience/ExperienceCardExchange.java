package com.jd.paas.custom.pojo.mongo.experience;

import com.jd.paas.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 体验卡兑换记录实体类
 */
@Document(collection = "ExperienceCardExchange")
public class ExperienceCardExchange extends BaseMallIdEntity {

    /**
     * 活动ID
     */
    private Long activityId;

    /**
     * 活动名称
     */
    private String activityName;


    /**
     * 兑换项目ID
     */
    private Long exchangeProjectId;

    /**
     * 兑换项目名称
     */
    private String exchangeProjectName;

    /**
     * 项目所属区域code
     */
    private Long projectRegionCode;

    /**
     * 项目所属区域名称
     */
    private String projectRegionName;

    /**
     * 体验卡卡样编码
     */
    private Long cardTypeId;

    /**
     * 会员卡名称
     */
    private String cardName;

    /**
     * 体验卡有效天数
     */
    private Integer cardValidDays;

    /**
     * 体验卡生效时间
     */
    private LocalDate cardExpiryStart;

    /**
     * 体验卡有效期
     */
    private LocalDateTime cardExpiryDate;

    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 用户名称
     */
    private String userName;

    /**
     * 用户手机号
     */
    private String userPhone;

    /**
     * 兑换模式
     */
    private Integer redemptionType;

    /**
     * 所用口令
     */
    private String usedPassword;

    /**
     * 所用兑换码
     */
    private String usedRedemption;

    /**
     * 业态 OwnerCardExchangeSettingsModule代表校验业主
     */
    private List<String> industryList;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public Long getExchangeProjectId() {
        return exchangeProjectId;
    }

    public void setExchangeProjectId(Long exchangeProjectId) {
        this.exchangeProjectId = exchangeProjectId;
    }

    public String getExchangeProjectName() {
        return exchangeProjectName;
    }

    public void setExchangeProjectName(String exchangeProjectName) {
        this.exchangeProjectName = exchangeProjectName;
    }

    public Long getProjectRegionCode() {
        return projectRegionCode;
    }

    public void setProjectRegionCode(Long projectRegionCode) {
        this.projectRegionCode = projectRegionCode;
    }

    public String getProjectRegionName() {
        return projectRegionName;
    }

    public void setProjectRegionName(String projectRegionName) {
        this.projectRegionName = projectRegionName;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public Integer getCardValidDays() {
        return cardValidDays;
    }

    public void setCardValidDays(Integer cardValidDays) {
        this.cardValidDays = cardValidDays;
    }

    public LocalDateTime getCardExpiryDate() {
        return cardExpiryDate;
    }

    public void setCardExpiryDate(LocalDateTime cardExpiryDate) {
        this.cardExpiryDate = cardExpiryDate;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getUserPhone() {
        return userPhone;
    }

    public void setUserPhone(String userPhone) {
        this.userPhone = userPhone;
    }

    public String getUsedPassword() {
        return usedPassword;
    }

    public void setUsedPassword(String usedPassword) {
        this.usedPassword = usedPassword;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }
    public List<String> getIndustryList() {
        return industryList;
    }

    public void setIndustryList(List<String> industryList) {
        this.industryList = industryList;
    }

    public LocalDate getCardExpiryStart() {
        return cardExpiryStart;
    }

    public void setCardExpiryStart(LocalDate cardExpiryStart) {
        this.cardExpiryStart = cardExpiryStart;
    }

    public String getUsedRedemption() {
        return usedRedemption;
    }

    public void setUsedRedemption(String usedRedemption) {
        this.usedRedemption = usedRedemption;
    }

    public Integer getRedemptionType() {
        return redemptionType;
    }

    public void setRedemptionType(Integer redemptionType) {
        this.redemptionType = redemptionType;
    }
}