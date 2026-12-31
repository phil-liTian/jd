package com.jd.mallcoo.cardvoucher.export.hostweb.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * Web配置类
 * 对应C#中的WebConfig
 *
 * @author mallcoo
 */
@Component
public class WebConfig {

    /**
     * 系统ID
     */
    public static final String SYSTEM_ID = "ts_coupon_export";

    /**
     * 系统名称
     */
    public static final String SYSTEM_NAME = "券数据导出服务";

    /**
     * 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）
     */
    private static Integer environmentType;

    /**
     * 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）
     */
    @Value("${environment.type:0}")
    private Integer envType;

    /**
     * Kafka消息队列配置信息
     */
    @Value("${tracing.log.kafka.broker:}")
    private String tracingLogKafkaBroker;

    /**
     * 券中心服务域名
     */
    @Value("${service.coupon2:}")
    private String serviceCoupon2;

    /**
     * 后台登录验证域名
     */
    @Value("${service.mp.auth:}")
    private String serviceMpAuth;

    /**
     * 获取环境类型
     *
     * @return 环境类型代码
     */
    public int getEnvironmentType() {
        if (environmentType == null) {
            environmentType = envType != null ? envType : 0;
        }
        return environmentType;
    }

    /**
     * 获取券中心服务域名
     *
     * @return 服务域名
     */
    public String getServiceCoupon2() {
        return serviceCoupon2;
    }

    /**
     * 获取后台登录验证域名
     *
     * @return 服务域名
     */
    public String getServiceMpAuth() {
        return serviceMpAuth;
    }

    /**
     * 获取Kafka消息队列配置
     *
     * @return Kafka broker地址
     */
    public String getTracingLogKafkaBroker() {
        return tracingLogKafkaBroker;
    }
}
