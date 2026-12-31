package com.jd.mallcoo.custom.mp.contract.base;

/**
 * @Author penghaiqing3
 * @Date 2025/11/4 15:25
 * @Desc 经纬度
 */
public class PostionLotDto {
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
