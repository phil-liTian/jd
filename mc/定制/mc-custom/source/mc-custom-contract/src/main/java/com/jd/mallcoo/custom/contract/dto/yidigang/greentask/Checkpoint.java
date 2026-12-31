package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;



public class Checkpoint {
    /**
     * 打卡点位奖励的绿意值
     */
    
    private Integer greenValue;
    /**
     * 点位名称
     */
    
    private String pointName;
    /**
     * 点位id
     */
    
    private String pointId;

    public Integer getGreenValue() {
        if (greenValue == null) {
            greenValue = 0;
        }
        return greenValue;
    }

    public void setGreenValue(Integer greenValue) {
        this.greenValue = greenValue;
    }

    public String getPointName() {
        return pointName;
    }

    public void setPointName(String pointName) {
        this.pointName = pointName;
    }

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }
}
