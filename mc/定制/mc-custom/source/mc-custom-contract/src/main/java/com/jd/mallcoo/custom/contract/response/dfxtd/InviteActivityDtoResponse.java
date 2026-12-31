package com.jd.mallcoo.custom.contract.response.dfxtd;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.CouponInformationModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class InviteActivityDtoResponse {

    @ApiModelProperty(value = "ID")
    private Long id;

    @ApiModelProperty("活动编号")
    private String activityNo;

    /**
     * 活动名称
     */
    @ApiModelProperty(value = "活动名称")
    private String title;

    /**
     * 副标题
     */
    @ApiModelProperty(value = "副标题")
    private String subTitle;

    /**
     * 活动时间
     */
    @ApiModelProperty(value = "活动开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;
    /**
     * 活动时间
     */
    @ApiModelProperty(value = "活动结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime endTime;

    /**
     * 目标卡级
     */
    @ApiModelProperty("目标卡级")
    private Long cardTypeID;
    @ApiModelProperty("CardLevel")
    private Integer cardLevel;
    @ApiModelProperty("CardTitle")
    private String cardTitle;

    /**
     * 限购人数 0;不限制
     * 活动限制参与人数
     */
    @ApiModelProperty(value = "活动限制参与人数")
    private Integer limitCount;

    /**
     * 参与人数
     */
    @ApiModelProperty(value = "参与人数")
    private Integer joinCount;

    /**
     * 详情图片地址
     */
    @ApiModelProperty(value = "详情图片地址")
    private String detailImage;

    /**
     * 活动规则
     */
    @ApiModelProperty(value = "活动规则")
    private String activityRules;

    //region 赠送
//    /**
//     * 购卡送积分
//     */
//    @ApiModelProperty(value = "购卡送积分")
//    private boolean hasRewardPoint;
//
//    /**
//     * 奖励积分值
//     */
//    @ApiModelProperty(value = "奖励积分值")
//    private Integer rewardBonus;

    /**
     * 购卡送券
     */
    @ApiModelProperty(value = "购卡送券")
    private boolean hasRewardCoupon;

    /**
     * 赠送多种券配置 - 投放渠道
     */
//    @ApiModelProperty(value = "赠送多种券配置")
//    private List<CouponInformationModel> rewardCouponInfoList;

    //endregion

    /**
     * 是否保级
     */
    @ApiModelProperty(value = "是否保级")
    private boolean hasProtection;

    /**
     * 活动状态
     * 1：上架
     * 2：下架
     */
    @ApiModelProperty(value = "活动状态: 1：上架/ 2：下架")
    private Integer status;

    @ApiModelProperty(value = "系统时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime systemTime;

    public LocalDateTime getSystemTime() {
        return systemTime;
    }

    public void setSystemTime(LocalDateTime systemTime) {
        this.systemTime = systemTime;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(Integer limitCount) {
        this.limitCount = limitCount;
    }

    public Integer getJoinCount() {
        return joinCount;
    }

    public void setJoinCount(Integer joinCount) {
        this.joinCount = joinCount;
    }

    public String getDetailImage() {
        return detailImage;
    }

    public void setDetailImage(String detailImage) {
        this.detailImage = detailImage;
    }

    public String getActivityRules() {
        return activityRules;
    }

    public void setActivityRules(String activityRules) {
        this.activityRules = activityRules;
    }

    public boolean isHasRewardCoupon() {
        return hasRewardCoupon;
    }

    public void setHasRewardCoupon(boolean hasRewardCoupon) {
        this.hasRewardCoupon = hasRewardCoupon;
    }

//    public List<CouponInformationModel> getRewardCouponInfoList() {
//        return rewardCouponInfoList;
//    }
//
//    public void setRewardCouponInfoList(List<CouponInformationModel> rewardCouponInfoList) {
//        this.rewardCouponInfoList = rewardCouponInfoList;
//    }

    public boolean isHasProtection() {
        return hasProtection;
    }

    public void setHasProtection(boolean hasProtection) {
        this.hasProtection = hasProtection;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
