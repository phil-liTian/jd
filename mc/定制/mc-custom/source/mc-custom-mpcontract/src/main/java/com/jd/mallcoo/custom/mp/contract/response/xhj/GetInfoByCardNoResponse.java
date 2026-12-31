package com.jd.mallcoo.custom.mp.contract.response.xhj;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionCardRuleDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionShopDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetInfoByCardNoResponse {

    @ApiModelProperty("昵称")
    private String nickName;
    @ApiModelProperty("姓名")
    private String userName;

    @ApiModelProperty("头像")
    private String avatar;

    @ApiModelProperty("手机")
    private String mobile;

    @ApiModelProperty("用户ID")
    private long UID;

    @ApiModelProperty("卡等级ID")
    private Integer cardTypeID;

    @ApiModelProperty("会员卡等级")
    private int cardLevel;

    @ApiModelProperty("当前会员卡名称")
    private String cardTitle;

    @ApiModelProperty("积分(当前拥有的)")
    private double bonus;

    @ApiModelProperty("缓存积分")
    private double cacheBonus;

    @ApiModelProperty("积分(累计的)")
    private double totalBonus;

    @ApiModelProperty("会员卡卡号")
    private String cardNo;

    @ApiModelProperty(value = "活动名称")
    private Long ruleID;

    @ApiModelProperty(value = "活动名称")
    private String activityName;

    @ApiModelProperty(value = "活动开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityBegin;

    @ApiModelProperty(value = "活动结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityEnd;

    @ApiModelProperty(value = "参与店铺")
//    private List<IntegralDeductionShopDto> shops;
    private IntegralDeductionShopDto shop;

    @ApiModelProperty(value = "活动描述")
    private String activityDescription;

    @ApiModelProperty("整单抵扣比率")
    private double orderDeductionRatio;

    @ApiModelProperty(value = "当前卡级抵扣规则")
    private IntegralDeductionCardRuleDto cardRule;

    @ApiModelProperty(value = "需要上传小票")
    private Boolean hasUploadImage;

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public double getCacheBonus() {
        return cacheBonus;
    }

    public void setCacheBonus(double cacheBonus) {
        this.cacheBonus = cacheBonus;
    }

    public double getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(double totalBonus) {
        this.totalBonus = totalBonus;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getRuleID() {
        return ruleID;
    }

    public void setRuleID(Long ruleID) {
        this.ruleID = ruleID;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public LocalDateTime getActivityBegin() {
        return activityBegin;
    }

    public void setActivityBegin(LocalDateTime activityBegin) {
        this.activityBegin = activityBegin;
    }

    public LocalDateTime getActivityEnd() {
        return activityEnd;
    }

    public void setActivityEnd(LocalDateTime activityEnd) {
        this.activityEnd = activityEnd;
    }

//    public List<IntegralDeductionShopDto> getShops() {
//        return shops;
//    }
//
//    public void setShops(List<IntegralDeductionShopDto> shops) {
//        this.shops = shops;
//    }

    public IntegralDeductionShopDto getShop() {
        return shop;
    }

    public void setShop(IntegralDeductionShopDto shop) {
        this.shop = shop;
    }

    public String getActivityDescription() {
        return activityDescription;
    }

    public void setActivityDescription(String activityDescription) {
        this.activityDescription = activityDescription;
    }

    public double getOrderDeductionRatio() {
        return orderDeductionRatio;
    }

    public void setOrderDeductionRatio(double orderDeductionRatio) {
        this.orderDeductionRatio = orderDeductionRatio;
    }

    public IntegralDeductionCardRuleDto getCardRule() {
        return cardRule;
    }

    public void setCardRule(IntegralDeductionCardRuleDto cardRule) {
        this.cardRule = cardRule;
    }

    public Boolean getHasUploadImage() {
        return hasUploadImage;
    }

    public void setHasUploadImage(Boolean hasUploadImage) {
        this.hasUploadImage = hasUploadImage;
    }
}
