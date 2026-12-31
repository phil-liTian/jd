package com.jd.mallcoo.custom.mp.contract.request.xinghePoint;


import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoV3Dto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionCardRuleDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionShopDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class SavePointDeductionRuleRequest extends IdRequest {

    /// <summary>
    /// 活动名称
    /// </summary>
    @ApiModelProperty(value = "活动名称")
    private String activityName;

    @ApiModelProperty(value = "活动介绍")
    private String activityIntroduce;

    /// <summary>
    /// 规则描述
    /// </summary>
    @ApiModelProperty(value = "规则描述")
    private String activityDescription;
    /// <summary>
    /// 活动开始时间
    /// </summary>
    @ApiModelProperty(value = "活动开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityBegin;
    /// <summary>
    /// 活动结束时间
    /// </summary>
    @ApiModelProperty(value = "活动结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityEnd;
    /// <summary>
    /// 是否有展示时间
    /// </summary>
    @ApiModelProperty(value = "是否有展示时间")
    private boolean hasShowTime;
    /// <summary>
    /// 展示开始时间
    /// </summary>
    @ApiModelProperty(value = "展示开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showTimeBegin;
    /// <summary>
    /// 展示结束时间
    /// </summary>
    @ApiModelProperty(value = "展示结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showTimeEnd;
    /// <summary>
    /// 是否有可用时段【周】
    /// </summary>
    @ApiModelProperty(value = "是否有可用时段【周】")
    private boolean hasAvailableWeek;

    /// <summary>
    /// 可用时段【周】周日:1.....周六:7
    /// </summary>
    @ApiModelProperty(value = "可用时段【周】周日:1.....周六:7")
    private List<Integer> weekDays;

    /// <summary>
    /// 是否有可用时段
    /// </summary>
    @ApiModelProperty(value = "是否有可用时段")
    private boolean hasAvailableTime;
    /// <summary>
    /// 每日可用时段开始时间
    /// </summary>
    @ApiModelProperty(value = "Avail每日可用时段开始时间ableTimeBegin")
    private String availableTimeBegin;
    /// <summary>
    /// 每日可用时段开始时间
    /// </summary>
    @ApiModelProperty(value = "每日可用时段开始时间")
    private String availableTimeEnd;
    /// <summary>
    /// 整单折扣比率
    /// </summary>
    @ApiModelProperty(value = "整单折扣比率")
    private double orderDeductionRatio;
    /// <summary>
    /// 活动总金额
    /// </summary>
    @ApiModelProperty(value = "活动总金额")
    private double activityTotalAmount;
    /// <summary>
    /// 是否单日总金额上限
    /// </summary>
    @ApiModelProperty(value = "是否单日总金额上限")
    private boolean hasSingeTotalAmountLimit;
    /// <summary>
    /// 单日总金额上限
    /// </summary>
    @ApiModelProperty(value = "单日总金额上限")
    private double singeTotalAmountLimit;

    /// <summary>
    /// 活动总笔数
    /// </summary>
    @ApiModelProperty(value = "活动总笔数")
    private int activitiesTotalNumber;
    /// <summary>
    /// 是否单日总笔数上限
    /// </summary>
    @ApiModelProperty(value = "是否单日总笔数上限")
    private boolean hasSingeTotalNumberLimit;
    /// <summary>
    /// 单日总笔数上限
    /// </summary>
    @ApiModelProperty(value = "单日总笔数上限")
    private int singeTotalNumberLimit;

    /// <summary>
    /// 当日累计抵扣金额
    /// </summary>
    @ApiModelProperty(value = "当日累计抵扣金额")
    private double singeTotalAmount;
    /// <summary>
    /// 累计到昨天的剩余金额
    /// </summary>
    @ApiModelProperty(value = "累计到昨天的剩余金额")
    private double yesterdayTotalAmountRemaining;
    /// <summary>
    /// 累计订单已抵扣金额
    /// </summary>
    @ApiModelProperty(value = "累计订单已抵扣金额")
    private double orderTotalAmount;

    /// <summary>
    /// 当日抵扣笔数
    /// </summary>
    @ApiModelProperty(value = "当日抵扣笔数")
    private int singeTotalCount;
    /// <summary>
    /// 累计到昨天的剩余笔数
    /// </summary>
    @ApiModelProperty(value = "累计到昨天的剩余笔数")
    private int yesterdayTotalNumberRemaining;
    /// <summary>
    /// 累计已抵扣笔数
    /// </summary>
    @ApiModelProperty(value = "累计已抵扣笔数")
    private long orderTotalCount;
    /// <summary>
    /// 参与店铺
    /// </summary>
    @ApiModelProperty(value = "参与店铺")
    private List<ShopInfoV3Dto> shops;
    /// <summary>
    /// 等级规则
    /// </summary>
    @ApiModelProperty(value = "等级规则")
    private List<IntegralDeductionCardRuleDto> cardRules;

    /// <summary>
    /// 付费会员
    /// </summary>
    @ApiModelProperty(value = "付费会员")
    private boolean payingMember;
    /// <summary>
    /// 倍数
    /// </summary>
    @ApiModelProperty(value = "倍数")
    private double multiple;
    /// <summary>
    /// 规则状态
    /// 0冻结
    /// 1正常
    /// 新建的规则默认状态为0,需要在列表手动开启
    /// </summary>
    @ApiModelProperty(value = "规则状态")
    private Integer status;
    /// <summary>
    /// 最后订单时间
    /// </summary>
    @ApiModelProperty(value = "最后订单时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime lastOrderTime;

    @ApiModelProperty(value = "需要上传小票")
    private Boolean hasUploadImage;

    public String getActivityIntroduce() {
        return activityIntroduce;
    }

    public void setActivityIntroduce(String activityIntroduce) {
        this.activityIntroduce = activityIntroduce;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getActivityDescription() {
        return activityDescription;
    }

    public void setActivityDescription(String activityDescription) {
        this.activityDescription = activityDescription;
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

    public boolean isHasShowTime() {
        return hasShowTime;
    }

    public void setHasShowTime(boolean hasShowTime) {
        this.hasShowTime = hasShowTime;
    }

    public LocalDateTime getShowTimeBegin() {
        return showTimeBegin;
    }

    public void setShowTimeBegin(LocalDateTime showTimeBegin) {
        this.showTimeBegin = showTimeBegin;
    }

    public LocalDateTime getShowTimeEnd() {
        return showTimeEnd;
    }

    public void setShowTimeEnd(LocalDateTime showTimeEnd) {
        this.showTimeEnd = showTimeEnd;
    }

    public boolean isHasAvailableWeek() {
        return hasAvailableWeek;
    }

    public void setHasAvailableWeek(boolean hasAvailableWeek) {
        this.hasAvailableWeek = hasAvailableWeek;
    }

    public List<Integer> getWeekDays() {
        return weekDays;
    }

    public void setWeekDays(List<Integer> weekDays) {
        this.weekDays = weekDays;
    }

    public boolean isHasAvailableTime() {
        return hasAvailableTime;
    }

    public void setHasAvailableTime(boolean hasAvailableTime) {
        this.hasAvailableTime = hasAvailableTime;
    }

    public String getAvailableTimeBegin() {
        return availableTimeBegin;
    }

    public void setAvailableTimeBegin(String availableTimeBegin) {
        this.availableTimeBegin = availableTimeBegin;
    }

    public String getAvailableTimeEnd() {
        return availableTimeEnd;
    }

    public void setAvailableTimeEnd(String availableTimeEnd) {
        this.availableTimeEnd = availableTimeEnd;
    }

    public double getOrderDeductionRatio() {
        return orderDeductionRatio;
    }

    public void setOrderDeductionRatio(double orderDeductionRatio) {
        this.orderDeductionRatio = orderDeductionRatio;
    }

    public double getActivityTotalAmount() {
        return activityTotalAmount;
    }

    public void setActivityTotalAmount(double activityTotalAmount) {
        this.activityTotalAmount = activityTotalAmount;
    }

    public boolean isHasSingeTotalAmountLimit() {
        return hasSingeTotalAmountLimit;
    }

    public void setHasSingeTotalAmountLimit(boolean hasSingeTotalAmountLimit) {
        this.hasSingeTotalAmountLimit = hasSingeTotalAmountLimit;
    }

    public double getSingeTotalAmountLimit() {
        return singeTotalAmountLimit;
    }

    public void setSingeTotalAmountLimit(double singeTotalAmountLimit) {
        this.singeTotalAmountLimit = singeTotalAmountLimit;
    }

    public int getActivitiesTotalNumber() {
        return activitiesTotalNumber;
    }

    public void setActivitiesTotalNumber(int activitiesTotalNumber) {
        this.activitiesTotalNumber = activitiesTotalNumber;
    }

    public boolean isHasSingeTotalNumberLimit() {
        return hasSingeTotalNumberLimit;
    }

    public void setHasSingeTotalNumberLimit(boolean hasSingeTotalNumberLimit) {
        this.hasSingeTotalNumberLimit = hasSingeTotalNumberLimit;
    }

    public int getSingeTotalNumberLimit() {
        return singeTotalNumberLimit;
    }

    public void setSingeTotalNumberLimit(int singeTotalNumberLimit) {
        this.singeTotalNumberLimit = singeTotalNumberLimit;
    }

    public double getSingeTotalAmount() {
        return singeTotalAmount;
    }

    public void setSingeTotalAmount(double singeTotalAmount) {
        this.singeTotalAmount = singeTotalAmount;
    }

    public double getYesterdayTotalAmountRemaining() {
        return yesterdayTotalAmountRemaining;
    }

    public void setYesterdayTotalAmountRemaining(double yesterdayTotalAmountRemaining) {
        this.yesterdayTotalAmountRemaining = yesterdayTotalAmountRemaining;
    }

    public double getOrderTotalAmount() {
        return orderTotalAmount;
    }

    public void setOrderTotalAmount(double orderTotalAmount) {
        this.orderTotalAmount = orderTotalAmount;
    }

    public int getSingeTotalCount() {
        return singeTotalCount;
    }

    public void setSingeTotalCount(int singeTotalCount) {
        this.singeTotalCount = singeTotalCount;
    }

    public int getYesterdayTotalNumberRemaining() {
        return yesterdayTotalNumberRemaining;
    }

    public void setYesterdayTotalNumberRemaining(int yesterdayTotalNumberRemaining) {
        this.yesterdayTotalNumberRemaining = yesterdayTotalNumberRemaining;
    }

    public long getOrderTotalCount() {
        return orderTotalCount;
    }

    public void setOrderTotalCount(long orderTotalCount) {
        this.orderTotalCount = orderTotalCount;
    }

    public List<ShopInfoV3Dto> getShops() {
        return shops;
    }

    public void setShops(List<ShopInfoV3Dto> shops) {
        this.shops = shops;
    }

    public List<IntegralDeductionCardRuleDto> getCardRules() {
        return cardRules;
    }

    public void setCardRules(List<IntegralDeductionCardRuleDto> cardRules) {
        this.cardRules = cardRules;
    }

    public boolean isPayingMember() {
        return payingMember;
    }

    public void setPayingMember(boolean payingMember) {
        this.payingMember = payingMember;
    }

    public double getMultiple() {
        return multiple;
    }

    public void setMultiple(double multiple) {
        this.multiple = multiple;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getLastOrderTime() {
        return lastOrderTime;
    }

    public void setLastOrderTime(LocalDateTime lastOrderTime) {
        this.lastOrderTime = lastOrderTime;
    }

    public Boolean getHasUploadImage() {
        return hasUploadImage;
    }

    public void setHasUploadImage(Boolean hasUploadImage) {
        this.hasUploadImage = hasUploadImage;
    }
}
