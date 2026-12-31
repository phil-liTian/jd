package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

public class SceneCarbonRes {
    @ApiModelProperty(value = "碳中和量，单位 kgco2(千克二氧化碳)")
    private double carbonNum;

    @ApiModelProperty(value = "单位 kgco2(千克二氧化碳)")
    private String unit;

    @ApiModelProperty(value = "绿豆芽唯一订单号")
    private String lvdoyaOrderId;

    @ApiModelProperty(value = "用户每日走路总步数，102出行的时候返回此参数")
    private int totalNum;

    @ApiModelProperty(value = "相比上次走了多少步，102出行的时候返回此参数")
    private int gone;

    public double getCarbonNum() {
        return carbonNum;
    }

    public void setCarbonNum(double carbonNum) {
        this.carbonNum = carbonNum;
    }

    public String getUnit() {
        return unit;
    }

    public void setUnit(String unit) {
        this.unit = unit;
    }

    public String getLvdoyaOrderId() {
        return lvdoyaOrderId;
    }

    public void setLvdoyaOrderId(String lvdoyaOrderId) {
        this.lvdoyaOrderId = lvdoyaOrderId;
    }

    public int getTotalNum() {
        return totalNum;
    }

    public void setTotalNum(int totalNum) {
        this.totalNum = totalNum;
    }

    public int getGone() {
        return gone;
    }

    public void setGone(int gone) {
        this.gone = gone;
    }
}
