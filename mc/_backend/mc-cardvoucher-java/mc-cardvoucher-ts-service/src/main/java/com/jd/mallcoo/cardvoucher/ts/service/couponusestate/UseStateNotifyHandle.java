//package com.jd.mallcoo.cardvoucher.ts.service.couponusestate;
//
//import com.jd.mallcoo.cardvoucher.ts.service.config.ServiceConfig;
//import com.jd.mallcoo.cardvoucher.ts.service.core.TaskHandle;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
//import java.time.Duration;
//
///**
// * 券状态变更推送任务 Handle
// * <p>
// * 对应 C#: UseStateNotifyHandle
// * </p>
// */
//@Slf4j
//@Component
//public class UseStateNotifyHandle extends TaskHandle {
//
//    private static final Lazy<UseStateNotifyHandle> LAZY = new Lazy<>(() ->
//        new UseStateNotifyHandle("券状态变更普通推送任务"));
//
//    public static UseStateNotifyHandle getInstance() {
//        return LAZY.getInstance();
//    }
//
//    @Autowired
//    private UseStateNotifyTask useStateNotifyTask;
//
//    @Autowired
//    private ServiceConfig serviceConfig;
//
//    private UseStateNotifyHandle(String serverName) {
//        super(serverName);
//        this.isFirst = false;
//    }
//
//    @Override
//    protected Duration getInterval() {
//        return Duration.ofSeconds(serviceConfig.getCouponUseStateNotifyTaskTime());
//    }
//
//    @Override
//    protected Runnable getProcessWorkRunnable() {
//        return this::processCouponExpired;
//    }
//
//    /**
//     * 调用方法
//     */
//    public void processCouponExpired() {
//        try {
//            log.info("UseStateNotifyHandle Job Start");
//            useStateNotifyTask.notify();
//        } catch (Exception ex) {
//            log.error("UseStateNotifyHandle Error, Message: {}", ex.getMessage(), ex);
//        }
//    }
//
//    /**
//     * 延迟初始化holder
//     */
//    private static class Lazy<T> {
//        private volatile T instance;
//        private final java.util.function.Supplier<T> supplier;
//
//        Lazy(java.util.function.Supplier<T> supplier) {
//            this.supplier = supplier;
//        }
//
//        T getInstance() {
//            if (instance == null) {
//                synchronized (this) {
//                    if (instance == null) {
//                        instance = supplier.get();
//                    }
//                }
//            }
//            return instance;
//        }
//    }
//}
