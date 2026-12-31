package com.jd.paas.custom.mp.core.client.mall2.dto;

/**
 * 地理位置类
 */
public class Loc {
    /** 经度 **/
    private double longitude;

    /** 纬度 **/
    private double latitude;

    public double getLongitude() {
        return longitude;
    }

    public void setLongitude(double longitude) {
        this.longitude = longitude;
    }

    public double getLatitude() {
        return latitude;
    }

    public void setLatitude(double latitude) {
        this.latitude = latitude;
    }
}
