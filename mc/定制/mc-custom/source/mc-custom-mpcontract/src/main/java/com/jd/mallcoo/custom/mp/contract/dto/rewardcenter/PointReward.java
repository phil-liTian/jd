package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

public class PointReward extends RewardBase {

    private Double point;

    private Boolean customPoint;
    /**
     * 单个用户奖励积分上限
     */
    private Double limitPoint;

    public Boolean getCustomPoint() {
        if(customPoint==null){
            customPoint=false;
        }
        return customPoint;
    }

    public void setCustomPoint(Boolean customPoint) {
        if (customPoint == null) {
            this.customPoint = false;
        }
        this.customPoint = customPoint;
    }

    public Double getLimitPoint() {
        return limitPoint;
    }

    public void setLimitPoint(Double limitPoint) {
        if (limitPoint == null) {
            limitPoint = 0D;
        }
        this.limitPoint = limitPoint;
    }

    public Double getPoint() {
        return point;
    }

    public void setPoint(Double point) {
        this.point = point;
    }

    @Override
    protected String Description() {
        String description = "";
        if (!getCustomPoint()) {
            if (limitPoint > 0) {
                description = String.format("%.2f积分，每人上限%.2f积分", point, limitPoint);
            } else {
                description = String.format("%.2f积分，无上限", point);
            }
        } else {
            if (limitPoint > 0) {
                description = String.format("业务系统传入，每人上限%.2f积分", limitPoint);
            } else {
                description = "业务系统传入，无上限";
            }
        }
        return description;
    }

    @Override
    public String validate() {
        if (getHasReward()&&!getCustomPoint() && (point == null || point <= 0)) {
            return "奖励积分错误";
        }
        if(point>limitPoint){
            return "领取上限不能小于奖励积分值";
        }
        return super.validate();
    }
}
