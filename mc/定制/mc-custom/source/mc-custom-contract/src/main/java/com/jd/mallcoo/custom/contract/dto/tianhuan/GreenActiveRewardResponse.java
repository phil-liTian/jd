package com.jd.mallcoo.custom.contract.dto.tianhuan;

import com.jd.mallcoo.custom.contract.base.BaseDto;

public class GreenActiveRewardResponse extends BaseDto {
    /**
     * 活动id
     */
    
    private Long activeId;
    /**
     * 活动名称
     */
    
    private String activeName;

    /**
     * 任务类型
     * 1：绿色消费
     * 2：绿动有礼
     * 3：低碳出行
     */
    
    private Integer taskType;
    /**
     * 1:积分
     * 2：券
     */
    
    private Integer rewardType;

    /**
     * 奖励积分值
     */
    
    private Double bonus;

    /**
     * 奖励券码
     */
    
    private String couponCode;
    /**
     * 奖励券名称
     */
    
    private String couponName;
    /**
     * 页面气泡是否点击
     * 积分奖励点击后发放，券奖励立即发放(券奖励时此字段只标识是否点击过)
     */
    
    private Boolean clicked;

//    /**
//     * 用户id
//     */
//
//    private Long userId;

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
        this.taskType = taskType;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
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

//    public Long getUserId() {
//        return userId;
//    }
//
//    public void setUserId(Long userId) {
//        this.userId = userId;
//    }
}
