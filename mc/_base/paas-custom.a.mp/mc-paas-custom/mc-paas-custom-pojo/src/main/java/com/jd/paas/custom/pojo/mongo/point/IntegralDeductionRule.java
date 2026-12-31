package com.jd.paas.custom.pojo.mongo.point;

import com.jd.paas.custom.pojo.mongo.base.BaseGroupIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 积分抵现 规则配置
 */
@Document(collection = "IntegralDeductionRule")
public class IntegralDeductionRule extends BaseGroupIDEntity {

    /// <summary>
    /// 活动名称
    /// </summary>
    @Field(value = "ActivityName")
    private String activityName;
    /// <summary>
    /// 活动描述
    /// </summary>
    @Field(value = "ActivityDescription")
    private String activityDescription;
    /// <summary>
    /// 活动开始时间
    /// </summary>
    @Field(value = "ActivityBegin")
    private LocalDateTime activityBegin;
    /// <summary>
    /// 活动结束时间
    /// </summary>
    @Field(value = "ActivityEnd")
    private LocalDateTime activityEnd;
    /// <summary>
    /// 是否有展示时间
    /// </summary>
    @Field(value = "HasShowTime")
    private boolean hasShowTime;
    /// <summary>
    /// 展示开始时间
    /// </summary>
    @Field(value = "ShowTimeBegin")
    private LocalDateTime showTimeBegin;
    /// <summary>
    /// 展示结束时间
    /// </summary>
    @Field(value = "ShowTimeEnd")
    private LocalDateTime showTimeEnd;
    /// <summary>
    /// 是否有可用时段【周】
    /// </summary>
    @Field(value = "HasAvailableWeek")
    private boolean hasAvailableWeek;

    /// <summary>
    /// 可用时段【周】周一:1.....周日:7
    /// </summary>
    @Field(value = "WeekDays")
    private List<Integer> weekDays;

    /// <summary>
    /// 是否有可用时段
    /// </summary>
    @Field(value = "HasAvailableTime")
    private boolean hasAvailableTime;
    /// <summary>
    /// 每日可用时段开始时间
    /// </summary>
    @Field(value = "AvailableTimeBegin")
    private String availableTimeBegin;
    /// <summary>
    /// 每日可用时段开始时间
    /// </summary>
    @Field(value = "AvailableTimeEnd")
    private String availableTimeEnd;
    /// <summary>
    /// 整单折扣比率
    /// </summary>
    @Field(value = "OrderDeductionRatio")
    private double orderDeductionRatio;
    /// <summary>
    /// 活动总金额
    /// </summary>
    @Field(value = "ActivityTotalAmount")
    private double activityTotalAmount;
    /// <summary>
    /// 是否单日总金额上限
    /// </summary>
    @Field(value = "HasSingeTotalAmountLimit")
    private boolean hasSingeTotalAmountLimit;
    /// <summary>
    /// 单日总金额上限
    /// </summary>
    @Field(value = "SingeTotalAmountLimit")
    private double singeTotalAmountLimit;

    /// <summary>
    /// 活动总笔数
    /// </summary>
    @Field(value = "ActivitiesTotalNumber")
    private int activitiesTotalNumber;
    /// <summary>
    /// 是否单日总笔数上限
    /// </summary>
    @Field(value = "HasSingeTotalNumberLimit")
    private boolean hasSingeTotalNumberLimit;
    /// <summary>
    /// 单日总笔数上限
    /// </summary>
    @Field(value = "SingeTotalNumberLimit")
    private int singeTotalNumberLimit;


    /// <summary>
    /// 当日累计抵扣金额
    /// </summary>
    @Field(value = "SingeTotalAmount")
    private double singeTotalAmount;
//    /// <summary>
//    /// 累计到昨天的剩余金额
//    /// </summary>
//    @Field(value = "YesterdayTotalAmountRemaining")
//    private double yesterdayTotalAmountRemaining;
    /// <summary>
    /// 累计订单已抵扣金额
    /// </summary>
    @Field(value = "OrderTotalAmount")
    private double orderTotalAmount;

    /// <summary>
    /// 当日抵扣笔数
    /// </summary>
    @Field(value = "SingeTotalCount")
    private int singeTotalCount;
//    /// <summary>
//    /// 累计到昨天的剩余笔数
//    /// </summary>
//    @Field(value = "YesterdayTotalNumberRemaining")
//    private int yesterdayTotalNumberRemaining;
    /// <summary>
    /// 累计已抵扣笔数
    /// </summary>
    @Field(value = "OrderTotalCount")
    private long orderTotalCount;
    /// <summary>
    /// 参与店铺
    /// </summary>
    @Field(value = "Shops")
    private List<IntegralDeductionShop> shops;
    /// <summary>
    /// 等级规则
    /// </summary>
    @Field(value = "CardRules")
    private List<IntegralDeductionCardRule> cardRules;

    /// <summary>
    /// 付费会员
    /// </summary>
    @Field(value = "PayingMember")
    private boolean payingMember;

    /**
     * 付费会员 抵扣规则
     */
    @Field(value = "VipCardRule")
    private IntegralDeductionCardRule vipCardRule;

    /// <summary>
    /// 倍数
    /// </summary>
    @Field(value = "Multiple")
    private double multiple;
    /// <summary>
    /// 规则状态
    /// 0冻结
    /// 1正常
    /// 新建的规则默认状态为0,需要在列表手动开启
    /// </summary>
    @Field(value = "Status")
    private Integer status;
    /// <summary>
    /// 最后订单时间
    /// </summary>
    @Field(value = "LastOrderTime")
    private LocalDateTime lastOrderTime;

    public IntegralDeductionCardRule getVipCardRule() {
        return vipCardRule;
    }

    public void setVipCardRule(IntegralDeductionCardRule vipCardRule) {
        this.vipCardRule = vipCardRule;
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

    public int getActivitiesTotalNumber() {
        return activitiesTotalNumber;
    }

    public void setActivitiesTotalNumber(int activitiesTotalNumber) {
        this.activitiesTotalNumber = activitiesTotalNumber;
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

    public double getSingeTotalAmount() {
        return singeTotalAmount;
    }

    public void setSingeTotalAmount(double singeTotalAmount) {
        this.singeTotalAmount = singeTotalAmount;
    }

//    public double getYesterdayTotalAmountRemaining() {
//        return yesterdayTotalAmountRemaining;
//    }
//
//    public void setYesterdayTotalAmountRemaining(double yesterdayTotalAmountRemaining) {
//        this.yesterdayTotalAmountRemaining = yesterdayTotalAmountRemaining;
//    }

    public double getOrderTotalAmount() {
        return orderTotalAmount;
    }

    public void setOrderTotalAmount(double orderTotalAmount) {
        this.orderTotalAmount = orderTotalAmount;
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

    public int getSingeTotalCount() {
        return singeTotalCount;
    }

    public void setSingeTotalCount(int singeTotalCount) {
        this.singeTotalCount = singeTotalCount;
    }

//    public int getYesterdayTotalNumberRemaining() {
//        return yesterdayTotalNumberRemaining;
//    }
//
//    public void setYesterdayTotalNumberRemaining(int yesterdayTotalNumberRemaining) {
//        this.yesterdayTotalNumberRemaining = yesterdayTotalNumberRemaining;
//    }

    public long getOrderTotalCount() {
        return orderTotalCount;
    }

    public void setOrderTotalCount(long orderTotalCount) {
        this.orderTotalCount = orderTotalCount;
    }

    public List<IntegralDeductionShop> getShops() {
        return shops;
    }

    public void setShops(List<IntegralDeductionShop> shops) {
        this.shops = shops;
    }

    public List<IntegralDeductionCardRule> getCardRules() {
        return cardRules;
    }

    public void setCardRules(List<IntegralDeductionCardRule> cardRules) {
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

}
