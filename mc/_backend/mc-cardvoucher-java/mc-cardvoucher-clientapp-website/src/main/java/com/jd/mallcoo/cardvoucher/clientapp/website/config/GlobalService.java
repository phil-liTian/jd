//package com.jd.mallcoo.cardvoucher.clientapp.website.config;
//
//import jakarta.annotation.PostConstruct;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
///**
// * 全局服务初始化
// * 对应C#: Mc.CardVoucher.ClientApp.WebSite.GlobalService
// * 用于初始化各种接口客户端
// *
// * @author mallcoo
// */
//@Slf4j
//@Component
//public class GlobalService {
//
//    @Autowired
//    private WebConfig webConfig;
//
//    @Autowired
//    private ClientUserClient clientUserClient;
//
//    @Autowired
//    private CouponClient couponClient;
//
//    @Autowired
//    private EchossClient echossClient;
//
//    @Autowired
//    private CatCouponClient catCouponClient;
//
//    @Autowired
//    private MallClient mallClient;
//
//    /**
//     * 初始化接口客户端
//     * 对应C#: GlobalService.Init()
//     */
//    @PostConstruct
//    public void init() {
//        log.info("开始初始化接口客户端...");
//
//        try {
//            // 初始化用户中心服务
//            initUserServiceClient();
//
//            // 初始化卡券V2接口服务
//            initCouponServiceClient();
//
//            // 初始化电子印章接口服务
//            initEchossServiceClient();
//
//            // 初始化猫管家接口服务
//            initCatCouponServiceClient();
//
//            // 初始化MallService接口服务
//            initMallServiceClient();
//
//            log.info("接口客户端初始化完成");
//        } catch (Exception e) {
//            log.error("接口客户端初始化失败", e);
//        }
//    }
//
//    /**
//     * 初始化用户中心服务
//     */
//    private void initUserServiceClient() {
//        try {
//            log.info("初始化用户中心客户端, URL: {}", webConfig.getServiceUser());
//            // RetrofitClient 自动配置
//        } catch (Exception e) {
//            log.error("用户中心客户端初始化失败", e);
//        }
//    }
//
//    /**
//     * 初始化卡券V2接口服务
//     */
//    private void initCouponServiceClient() {
//        try {
//            log.info("初始化卡券服务客户端, URL: {}", webConfig.getServiceCoupon2());
//            // RetrofitClient 自动配置
//        } catch (Exception e) {
//            log.error("卡券服务客户端初始化失败", e);
//        }
//    }
//
//    /**
//     * 初始化电子印章接口服务
//     */
//    private void initEchossServiceClient() {
//        try {
//            log.info("初始化电子印章服务客户端, URL: {}", webConfig.getServiceEchoss());
//            // RetrofitClient 自动配置
//        } catch (Exception e) {
//            log.error("电子印章服务客户端初始化失败", e);
//        }
//    }
//
//    /**
//     * 初始化猫管家接口服务
//     */
//    private void initCatCouponServiceClient() {
//        try {
//            log.info("初始化猫管家服务客户端, URL: {}", webConfig.getServiceCatCoupon());
//            // RetrofitClient 自动配置
//        } catch (Exception e) {
//            log.error("猫管家服务客户端初始化失败", e);
//        }
//    }
//
//    /**
//     * 初始化MallService接口服务
//     */
//    private void initMallServiceClient() {
//        try {
//            log.info("初始化商场服务客户端, URL: {}", webConfig.getServiceMall());
//            // RetrofitClient 自动配置
//        } catch (Exception e) {
//            log.error("商场服务客户端初始化失败", e);
//        }
//    }
//}
