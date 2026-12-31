package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 位置信息
 */
@ApiModel("位置信息")
public class Location {

    @ApiModelProperty(value = "经度", required = false)
    private double Longitude;

    @ApiModelProperty(value = "纬度", required = false)
    private double Latitude;

    public double getLongitude() {
        return Longitude;
    }

    public void setLongitude(double Longitude) {
        this.Longitude = Longitude;
    }

    public double getLatitude() {
        return Latitude;
    }

    public void setLatitude(double Latitude) {
        this.Latitude = Latitude;
    }
}
