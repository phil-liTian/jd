package com.jd.mallcoo.cardvoucher.ts.mpsend.hostweb.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * 配置信息管理
 */
@Component
public class WebConfig {

    //region 固定配置

    /**
     * 系统ID
     */
    public static final String SYSTEM_ID = "ts_Couponmc_mpsend";

    /**
     * 系统名称
     */
    public static final String SYSTEM_NAME = "猫酷后台发券调度服务";

    /**
     * 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）
     */
    private static Integer environmentType;

    @Value("${app.environment.type:0}")
    public void setEnvironmentType(Integer value) {
        environmentType = value;
    }

    public static Integer getEnvironmentType() {
        return environmentType;
    }

    /**
     * Kafka消息队列配置信息
     */
    private static String tracingLogKafkaBroker;

    @Value("${kafka.broker:}")
    public void setTracingLogKafkaBroker(String value) {
        tracingLogKafkaBroker = value;
    }

    public static String getTracingLogKafkaBroker() {
        return tracingLogKafkaBroker;
    }

    //endregion

    //region 站点域名配置
    /**
     * 用户中心接口域名
     */
    private static String serviceUser;

    @Value("${service.user:}")
    public void setServiceUser(String value) {
        serviceUser = value;
    }

    public static String getServiceUser() {
        return serviceUser;
    }

    /**
     * 券中心接口域名
     */
    private static String serviceCoupon;

    @Value("${service.coupon:}")
    public void setServiceCoupon(String value) {
        serviceCoupon = value;
    }

    public static String getServiceCoupon() {
        return serviceCoupon;
    }

    /**
     * BI 数据服务域名
     */
    private static String serviceEyes;

    @Value("${service.eyes:}")
    public void setServiceEyes(String value) {
        serviceEyes = value;
    }

    public static String getServiceEyes() {
        return serviceEyes;
    }

    /**
     * 消息中心2.0
     */
    private static String serviceMessageCenter2;

    @Value("${service.message-center2:}")
    public void setServiceMessageCenter2(String value) {
        serviceMessageCenter2 = value;
    }

    public static String getServiceMessageCenter2() {
        return serviceMessageCenter2;
    }
    //endregion
}
