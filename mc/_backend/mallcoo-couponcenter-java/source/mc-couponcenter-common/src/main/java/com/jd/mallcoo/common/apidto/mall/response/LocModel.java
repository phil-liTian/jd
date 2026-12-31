package com.jd.mallcoo.common.apidto.mall.response;

/**
 * 地理位置类
 */
public class LocModel {

    /**
     * 经度
     */
    private  double longitude;


    /**
     * 纬度
     */
    private double latitude;

    public LocModel() {
    }

    public LocModel(double longitude, double latitude) {
        this.longitude = longitude;
        this.latitude = latitude;
    }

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
