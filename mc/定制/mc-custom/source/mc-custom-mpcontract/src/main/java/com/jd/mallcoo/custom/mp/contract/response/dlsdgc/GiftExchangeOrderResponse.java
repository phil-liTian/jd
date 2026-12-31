package com.jd.mallcoo.custom.mp.contract.response.dlsdgc;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ExchangeStatusEnum;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class GiftExchangeOrderResponse {

    /**id*/
    @ApiModelProperty(value = "兑换记录ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
    
    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号")
    @ExcelAttribute(order = 1, headerName = "订单号")
    private String orderNum;

    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private long userId;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    @ExcelAttribute(order =8, headerName = "券规则编号")
    private String memberCard;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @ExcelAttribute(order =7, headerName = "券规则编号")
    private String mobile;

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID")
    @ExcelAttribute(order = 2, headerName = "活动ID")
    private long activityID;

    /**
     * 活动名称
     */
    @ApiModelProperty(value = "活动名称")
    @ExcelAttribute(order = 3, headerName = "活动名称")
    private String activityName;
    /**
     * 礼品名称
     */
    @ApiModelProperty(value = "礼品名称")
    @ExcelAttribute(order = 4, headerName = "礼品名称")
    private String giftName;
    /**
     * 券名称
     */
    @ApiModelProperty(value = "券名称")
    @ExcelAttribute(order = 5, headerName = "券名称")
    private String couponName;


    /**
     * 券编号
     */
    @ApiModelProperty(value = "券编号")
    @ExcelAttribute(order = 6, headerName = "券规则编号")
    private String ruleNo;


    /**
     * 兑换时间
     */
    @ApiModelProperty(value = "兑换时间")
    @ExcelAttribute(order =9, headerName = "兑换时间",dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeTime;


    /**
     * 实扣积分
     */
    @ApiModelProperty(value = "实扣积分")
    @ExcelAttribute(order =10, headerName = "实扣积分")
    private double deductBonus;


    /** 订单状态
     * 1:兑换成功（积分扣减成功，发券成功）
     * 2：积分扣减失败
     * 3：积分扣减成功，发券失败
     * 4：积分扣减成功，发券失败，积分回滚
     */
    @ApiModelProperty(value = "订单状态")
    @ExcelAttribute(order =11, headerName = "订单状态",enumValueType = 2,enumClazz = ExchangeStatusEnum.class )
    private Integer exchangeStatus;

    ///**
    // * 日志
    // */
    //@ApiModelProperty(value = "日志")
    //private List<OperateLogDto> logs;

    /**
     * 兑换时间
     */
    @ApiModelProperty("兑换时间")
    private String exchangeTimeStr;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    private LocalDateTime createTime;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    private String createTimeStr;

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public String getOrderNum() {
        return orderNum;
    }

    public void setOrderNum(String orderNum) {
        this.orderNum = orderNum;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMemberCard() {
        return memberCard;
    }

    public void setMemberCard(String memberCard) {
        this.memberCard = memberCard;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getActivityID() {
        return activityID;
    }

    public void setActivityID(long activityID) {
        this.activityID = activityID;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public double getDeductBonus() {
        return deductBonus;
    }

    public void setDeductBonus(double deductBonus) {
        this.deductBonus = deductBonus;
    }

    public Integer getExchangeStatus() {
        return exchangeStatus;
    }

    public void setExchangeStatus(Integer exchangeStatus) {
        this.exchangeStatus = exchangeStatus;
    }

    //public List<OperateLogDto> getLogs() {
    //    return logs;
    //}
    //
    //public void setLogs(List<OperateLogDto> logs) {
    //    this.logs = logs;
    //}

    public String getExchangeTimeStr() {
        return exchangeTimeStr;
    }

    public void setExchangeTimeStr(String exchangeTimeStr) {
        this.exchangeTimeStr = exchangeTimeStr;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
