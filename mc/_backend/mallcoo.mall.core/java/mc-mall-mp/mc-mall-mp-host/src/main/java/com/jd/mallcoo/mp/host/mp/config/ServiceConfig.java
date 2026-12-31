package com.jd.mallcoo.mp.host.mp.config;

import java.util.List;

/**
 * 服务配置类
 * 对应 C#: ServiceConfig
 */
public class ServiceConfig {
    
    private static List<String> cityList;
    
    /**
     * 获取城市列表
     */
    public static List<String> getCityList() {
        return cityList;
    }
    
    /**
     * 设置城市列表
     */
    public static void setCityList(List<String> cityList) {
        ServiceConfig.cityList = cityList;
    }
}
