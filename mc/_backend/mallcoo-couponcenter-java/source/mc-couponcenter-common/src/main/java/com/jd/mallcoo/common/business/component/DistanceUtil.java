package com.jd.mallcoo.common.business.component;

/**
 * 距离帮助类
 */
public class DistanceUtil {
    // 地球半径，单位米
    private static final double EARTH_RADIUS = 6378137;

    /**
     * 计算两点位置的距离，返回两点的距离，单位：米
     * 该公式为GOOGLE提供，误差小于0.2米
     *
     * @param lng1 第一点经度
     * @param lat1 第一点纬度
     * @param lng2 第二点经度
     * @param lat2 第二点纬度
     * @return 两点间的距离，单位：米
     */
    public static double getDistance(double lng1, double lat1, double lng2, double lat2) {
        // 将wgs84坐标系转换为bd09（注：后台配置的商场位置是bd09，前端获取的是wgs84，所以需要此转换）
        double[] pos1 = CoordinateConvert.wgs84toBd09(lng1, lat1);
        lng1 = pos1[0];
        lat1 = pos1[1];

        double radLat1 = rad(lat1);
        double radLng1 = rad(lng1);
        double radLat2 = rad(lat2);
        double radLng2 = rad(lng2);
        double a = radLat1 - radLat2;
        double b = radLng1 - radLng2;
        double result = 2 * Math.asin(Math.sqrt(Math.pow(Math.sin(a / 2), 2) + Math.cos(radLat1) * Math.cos(radLat2) * Math.pow(Math.sin(b / 2), 2))) * EARTH_RADIUS;
        return result;
    }

    /**
     * 经纬度转化成弧度
     *
     * @param d 角度值
     * @return 弧度值
     */
    private static double rad(double d) {
        return d * Math.PI / 180d;
    }
}

/**
 * 坐标转换工具类
 * 注：此类为示例，实际使用时需要实现完整的坐标转换逻辑
 */
class CoordinateConvert {
    /**
     * WGS84坐标系转换为BD09坐标系
     *
     * @param lng WGS84经度
     * @param lat WGS84纬度
     * @return 转换后的BD09坐标，数组第一个元素为经度，第二个元素为纬度
     */
    public static double[] wgs84toBd09(double lng, double lat) {
        // 这里需要实现完整的坐标转换算法
        // 此处仅为示例，实际应用中需要替换为真实的转换逻辑
        return new double[]{lng, lat};
    }
}
