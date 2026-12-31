package com.jd.mallcoo.custom.pojo.mongo.common;

/**
 * @Author penghaiqing3
 * @Date 2025/11/4 15:23
 * @Desc 地理位置坐标
 */
public class PostionLot {

    /**
     * 经度
     */
    private double longitude;

    /**
     * 纬度
     */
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
