package com.jd.mallcoo.cardvoucher.clientapp.website.config;

import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;

import javax.annotation.PostConstruct;

/**
 * Web 配置信息管理
 * 对应 C#: Mc.CardVoucher.ClientApp.WebSite.WebConfig
 *
 * @author mallcoo
 */
@Slf4j
@Data
@Configuration
public class WebConfig {

    // ==================== 固定配置 ====================

    /**
     * 业务来源-券中心
     */
    public static final String BUSINESS_SOURCE_ID = "31";

    /**
     * 数据加密Key
     */
    @Value("${web.pwd-key:y.@3f%*x}")
    private String pwdKey;

    /**
     * 系统ID
     */
    @Value("${web.system-id:Coupon_WebApp}")
    private String systemID;

    /**
     * 系统名称
     */
    @Value("${web.system-name:卡券系统C端}")
    private String systemName;

    /**
     * 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）
     */
    @Value("${web.environment-type:0}")
    private int environmentType;

    /**
     * 过期券的查询天数
     */
    @Value("${web.coupon-overdue-count:30}")
    private int couponOverdueCount;

    /**
     * 站点关键字
     */
    public static final String WEB_SITE_KEY = "wsk_coupon";

    /**
     * Kafka消息队列配置信息
     */
    @Value("${kafka.tracing-log-broker:}")
    private String tracingLogKafkaBroker;

    // ==================== 配置系统初始化的值 ====================

    /**
     * OPService的接口服务地址
     */
    @Value("${service.op-service:}")
    private String serviceOPService;

    /**
     * 抽奖前端地址
     */
    @Value("${site.lottery:}")
    private String siteLottery;

    /**
     * V3抽奖接口服务地址
     */
    @Value("${service.lottery:}")
    private String serviceLottery;

    /**
     * 用户中心服务地址
     */
    @Value("${service.user:}")
    private String serviceUser;

    /**
     * 卡券接口服务地址
     */
    @Value("${service.coupon:}")
    private String serviceCoupon;

    /**
     * 卡券接口服务2地址
     */
    @Value("${service.coupon2:}")
    private String serviceCoupon2;

    /**
     * 电子印章service地址
     */
    @Value("${service.echoss:}")
    private String serviceEchoss;

    /**
     * 猫管家service地址
     */
    @Value("${service.cat-coupon:}")
    private String serviceCatCoupon;

    /**
     * 商场服务地址
     */
    @Value("${service.mall:}")
    private String serviceMall;

    /**
     * 券码导出C端API地址
     */
    @Value("${site.coupon-code-export:}")
    private String siteCouponCodeExport;

    /**
     * home api的第二套域名配置，用于外网访问
     */
    @Value("${site.home-api2:}")
    private String siteDomainHomeAPI2;

    /**
     * 资源站点域名
     */
    @Value("${site.domain-res:}")
    private String siteDomainRes;

    @PostConstruct
    public void init() {
        log.info("WebConfig initialized. SystemID: {}, EnvironmentType: {}", systemID, environmentType);
    }

    // ==================== Getter 方法（兼容静态访问）====================

    public String getPwdKey() {
        return pwdKey;
    }

    public String getSystemID() {
        return systemID;
    }

    public String getSystemName() {
        return systemName;
    }

    public int getEnvironmentType() {
        return environmentType;
    }

    public int getCouponOverdueCount() {
        return couponOverdueCount;
    }

    public String getTracingLogKafkaBroker() {
        return tracingLogKafkaBroker;
    }

    public String getServiceOPService() {
        return serviceOPService;
    }

    public String getSiteLottery() {
        return siteLottery;
    }

    public String getServiceLottery() {
        return serviceLottery;
    }

    public String getServiceUser() {
        return serviceUser;
    }

    public String getServiceCoupon() {
        return serviceCoupon;
    }

    public String getServiceCoupon2() {
        return serviceCoupon2;
    }

    public String getServiceEchoss() {
        return serviceEchoss;
    }

    public String getServiceCatCoupon() {
        return serviceCatCoupon;
    }

    public String getServiceMall() {
        return serviceMall;
    }

    public String getSiteCouponCodeExport() {
        return siteCouponCodeExport;
    }
    public String getSiteDomainHomeAPI2() {
        return siteDomainHomeAPI2;
    }

    public String getSiteDomainRes() {
        return siteDomainRes;
    }

}
