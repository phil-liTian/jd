package com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive;

public class ToBeClicked {
    /**
     * 1:积分
     * 2：券
     */
    private Integer type;
    /**
     * 奖励id
     */
    private Long greenActiveRewardId;
    /**
     * 积分值
     */
    private Double bonus;
    /**
     * 任务类型
     * 1：绿色消费
     * 2：绿动有礼
     * 3：低碳出行
     */

    private Integer taskType;
    private String couponName;

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getGreenActiveRewardId() {
        return greenActiveRewardId;
    }

    public void setGreenActiveRewardId(Long greenActiveRewardId) {
        this.greenActiveRewardId = greenActiveRewardId;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }
}
