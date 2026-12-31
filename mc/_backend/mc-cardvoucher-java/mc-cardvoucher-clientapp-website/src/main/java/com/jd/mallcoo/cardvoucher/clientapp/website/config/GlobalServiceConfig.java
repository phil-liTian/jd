//package com.jd.mallcoo.cardvoucher.clientapp.website.config;
//
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.context.annotation.Configuration;
//
//import javax.annotation.PostConstruct;
//
///**
// * 全局服务配置
// * 用于初始化各种客户端和服务
// * 对应 C#: Mc.CardVoucher.ClientApp.WebSite.GlobalService
// *
// * @author mallcoo
// */
//@Slf4j
//@Configuration
//public class GlobalServiceConfig {
//
//    /**
//     * 初始化方法
//     * 在应用启动时执行
//     */
//    @PostConstruct
//    public void init() {
//        log.info("Initializing Global Service...");
//
//        // 在 Java Spring Boot 中，Retrofit 客户端通过 @RetrofitClient 注解自动配置
//        // 不需要像 C# 那样手动初始化 RpcHttpClient
//        // 相关配置在 application.yml 中：
//        // retrofit:
//        //   base-url: xxx
//
//        // 如果需要进行额外的客户端初始化，可以在这里进行
//        initOPService();
//        initUserService();
//        initCouponService();
//        initEchossService();
//        initCatCouponService();
//        initMallService();
//
//        log.info("Global Service initialized successfully.");
//    }
//
//    /**
//     * 初始化 OPService 接口服务
//     */
//    private void initOPService() {
//        log.debug("Initializing OPService client...");
//        // C#: var opRpc = new RpcHttpClient(WebConfig.Service_OPService);
//        // opRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
//        // Mc.OPService.Client.APIClient.Init(opRpc);
//        //
//        // Java: 通过 @RetrofitClient 和 @Intercept 自动配置
//    }
//
//    /**
//     * 初始化用户中心服务
//     */
//    private void initUserService() {
//        log.debug("Initializing User Service client...");
//        // C#: var userServiceRpc = new RpcHttpClient(WebConfig.Service_User);
//        // userServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
//        // Mc.ClientUser.Service.Client.APIClient.Init(userServiceRpc);
//    }
//
//    /**
//     * 初始化卡券接口服务
//     */
//    private void initCouponService() {
//        log.debug("Initializing Coupon Service client...");
//        // C#: var cvServiceRpc2 = new RpcHttpClient(WebConfig.Service_Coupon2);
//        // cvServiceRpc2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
//        // Mc.Coupon.API.Client.V1.CouponAPIClient.Init(cvServiceRpc2);
//    }
//
//    /**
//     * 初始化电子印章接口服务
//     */
//    private void initEchossService() {
//        log.debug("Initializing Echoss Service client...");
//        // C#: RpcHttpClient echossServiceRpc = new RpcHttpClient(WebConfig.Service_Echoss);
//        // echossServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
//        // Mc.Echoss.Service.Client.APIClient.Init(echossServiceRpc);
//    }
//
//    /**
//     * 初始化猫管家接口服务
//     */
//    private void initCatCouponService() {
//        log.debug("Initializing CatCoupon Service client...");
//        // C#: RpcHttpClient catCouponServiceRpc = new RpcHttpClient(WebConfig.Service_CatCoupon);
//        // catCouponServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
//        // Mc.CatCoupon.API.Client.CatCouponAPIClient.Init(catCouponServiceRpc);
//    }
//
//    /**
//     * 初始化 MallService 接口服务
//     */
//    private void initMallService() {
//        log.debug("Initializing Mall Service client...");
//        // C#: RpcHttpClient mallServiceRpc = new RpcHttpClient(WebConfig.Service_Mall);
//        // mallServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
//        // Mc.Mall.Client.APIClient.Init(mallServiceRpc);
//    }
//}
