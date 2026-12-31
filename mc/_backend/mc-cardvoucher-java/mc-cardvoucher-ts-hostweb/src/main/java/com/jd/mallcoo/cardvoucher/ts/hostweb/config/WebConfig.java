package com.jd.mallcoo.cardvoucher.ts.hostweb.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;

/**
 * 配置信息管理
 * 对应C#中的 WebConfig
 *
 * @author mallcoo
 */
@Configuration
public class WebConfig {

    // ==================== 固定配置 ====================

    /**
     * 系统ID
     */
    public static final String SYSTEM_ID = "ts_Couponmc";

    /**
     * 系统名称
     */
    public static final String SYSTEM_NAME = "猫酷券调度服务";

    /**
     * 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）
     */
    @Value("${environment.type:0}")
    private int environmentType;

    /**
     * Kafka消息队列配置信息
     */
    @Value("${tracing.log.kafka.broker:}")
    private String tracingLogKafkaBroker;

    // ==================== 站点域名配置 ====================

    /**
     * 用户中心接口域名
     */
    @Value("${service.user:}")
    private String serviceUser;

    /**
     * 券中心接口域名
     */
    @Value("${service.coupon:}")
    private String serviceCoupon;

    /**
     * UniqueCode服务
     */
    @Value("${service.ucode:}")
    private String serviceUCode;

    /**
     * 消息中心服务
     */
    @Value("${service.message.center:}")
    private String serviceMessageCenter;

    /**
     * 团购服务
     */
    @Value("${service.tuan:}")
    private String serviceTuan;

    // Getters
    public int getEnvironmentType() {
        return environmentType;
    }

    public String getTracingLogKafkaBroker() {
        return tracingLogKafkaBroker;
    }

    public String getServiceUser() {
        return serviceUser;
    }

    public String getServiceCoupon() {
        return serviceCoupon;
    }

    public String getServiceUCode() {
        return serviceUCode;
    }

    public String getServiceMessageCenter() {
        return serviceMessageCenter;
    }

    public String getServiceTuan() {
        return serviceTuan;
    }
}
