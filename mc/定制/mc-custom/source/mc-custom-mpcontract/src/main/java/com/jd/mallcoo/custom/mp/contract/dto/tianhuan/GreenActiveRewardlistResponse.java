package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;

public class GreenActiveRewardlistResponse extends BaseDto {
    /**
     * 活动id
     */
    @ExcelProperty("活动id")
    private Long activeId;
    /**
     * 活动名称
     */
    @ExcelProperty("活动名称")
    private String activeName;

    /**
     * 任务类型
     * 1：绿色消费
     * 2：绿动有礼
     * 3：低碳出行
     */
    @ExcelIgnore
    private Integer taskType;
    @ExcelProperty("任务类型")
    private String strTaskType;

    /**
     * 1:积分
     * 2：券
     */
    @ExcelIgnore
    private Integer rewardType;
    @ExcelProperty("奖励类型")
    private String strTewardType;

    /**
     * 奖励积分值
     */
    @ExcelProperty("积分值")
    private Double bonus;
    /**
     * 积分奖励唯一标识
     */
    @ExcelIgnore
    private String bonusRefId;
    /**
     * 奖励券码
     */
    @ExcelProperty("券码")
    private String couponCode;
    /**
     * 奖励券名称
     */
    @ExcelProperty("券名称")
    private String couponName;
    /**
     * 页面气泡是否点击
     * 积分奖励点击后发放，券奖励立即发放(券奖励时此字段只标识是否点击过)
     */
    @ExcelIgnore
    private Boolean clicked;

    /**
     * 用户id
     */
    @ExcelProperty("用户id")
    private Long userId;
    @ExcelProperty("手机号")
    private String mobile;
    @ExcelProperty("会员卡号")
    private String cardNo;
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime grantTime;
    @ExcelProperty("发放时间")
    private String txtgrantTime;
    @ExcelIgnore
    private String tradeID;
    @ExcelIgnore
    private Long stepId;
    @ExcelIgnore
    private Long rewardOrderId;
    @ExcelProperty("消费金额")
    private Double amount;
    @ExcelProperty("商户编号")
    private String shopCode;
    @ExcelProperty("商户名称")
    private String shopName;
    @ExcelProperty("商户ID")
    private Long shopID;
    /**
     * 发放状态
     * 0：待发放
     * 1：已发放
     * -1：发放失败
     */
    @ExcelIgnore
    private Integer status;
    @ExcelProperty("发放状态")
    private String txtStatus;
    @ExcelIgnore
    private String msg;
    @ExcelIgnore
    private Boolean timesReward;
    @ExcelProperty("奖励标识")
    private String txtTimesReward;

    public String getTxtStatus() {
        return txtStatus;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public Boolean getTimesReward() {
        return timesReward;
    }

    public String getTxtTimesReward() {
        return txtTimesReward;
    }

    public void setTimesReward(Boolean timesReward) {
        if (timesReward != null && timesReward && taskType == 1) {
            txtTimesReward = "消费笔数奖励";
        } else {
            txtTimesReward = "普通奖励";
        }
        this.timesReward = timesReward;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        txtStatus="";
        if(status!=null){
            switch (status){
                case -1:
                    txtStatus="发放失败";
                    break;
                case 1:
                    txtStatus="已发放";
                    break;
                case 0:
                    txtStatus="待发放";
                    break;
            }
        }
        this.status = status;
    }

    public LocalDateTime getGrantTime() {
        return grantTime;
    }

    public void setGrantTime(LocalDateTime grantTime) {
        if(grantTime!=null){
            txtgrantTime=DateTimeUtil.getLocalDateTimeToStr(grantTime,null);
        }
        this.grantTime = grantTime;
    }

    public String getTxtgrantTime() {
        return txtgrantTime;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getTxtCreateTime() {
        return DateTimeUtil.getLocalDateTimeToStr(super.getCreateTime(),null);
    }


    public String getStrTaskType() {
        return strTaskType;
    }

    public String getStrTewardType() {
        return strTewardType;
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

    public Long getActiveId() {
        return activeId;
    }

    public void setActiveId(Long activeId) {
        this.activeId = activeId;
    }

    public String getActiveName() {
        return activeName;
    }

    public void setActiveName(String activeName) {
        this.activeName = activeName;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        switch (taskType){
            case 1:
                strTaskType="绿色消费";
                break;
            case 2:
                strTaskType="绿动有礼";
                break;
            case 3:
                strTaskType="低碳出行";
                break;
        }
        this.taskType = taskType;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        switch (rewardType) {
            case 1:
                strTewardType = "积分";
                break;
            case 2:
                strTewardType = "券";
                break;
        }
        this.rewardType = rewardType;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getBonusRefId() {
        return bonusRefId;
    }

    public void setBonusRefId(String bonusRefId) {
        this.bonusRefId = bonusRefId;
    }

    public String getCouponCode() {
        return couponCode;
    }

    public void setCouponCode(String couponCode) {
        this.couponCode = couponCode;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public Boolean getClicked() {
        return clicked;
    }

    public void setClicked(Boolean clicked) {
        this.clicked = clicked;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getTradeID() {
        return tradeID;
    }

    public void setTradeID(String tradeID) {
        this.tradeID = tradeID;
    }

    public Long getStepId() {
        return stepId;
    }

    public void setStepId(Long stepId) {
        this.stepId = stepId;
    }

    public Long getRewardOrderId() {
        return rewardOrderId;
    }

    public void setRewardOrderId(Long rewardOrderId) {
        this.rewardOrderId = rewardOrderId;
    }
}
