package com.jd.mallcoo.custom.mp.contract.base;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

/**
 * @Autor： ygm
 * @date： 2022/1/13
 * @description：经纬度
 */
public class PositionInfo implements Serializable {

    @ApiModelProperty("经度")
    private String longitude;

    @ApiModelProperty("纬度")
    private String latitude;

    public String getLongitude() {
        return longitude;
    }

    public void setLongitude(String longitude) {
        this.longitude = longitude;
    }

    public String getLatitude() {
        return latitude;
    }

    public void setLatitude(String latitude) {
        this.latitude = latitude;
    }
}
