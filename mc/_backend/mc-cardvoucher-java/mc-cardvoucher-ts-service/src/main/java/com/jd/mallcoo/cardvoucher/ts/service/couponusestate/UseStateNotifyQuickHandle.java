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
// * 券状态变更推送任务 Handle (快速推送)
// * <p>
// * 对应 C#: UseStateNotifyQuickHandle
// * </p>
// */
//@Slf4j
//@Component
//public class UseStateNotifyQuickHandle extends TaskHandle {
//
//    private static final Lazy<UseStateNotifyQuickHandle> LAZY = new Lazy<>(() ->
//        new UseStateNotifyQuickHandle("券状态变更快速推送任务"));
//
//    public static UseStateNotifyQuickHandle getInstance() {
//        return LAZY.getInstance();
//    }
//
//    @Autowired
//    private UseStateNotifyQuickTask useStateNotifyQuickTask;
//
//    @Autowired
//    private ServiceConfig serviceConfig;
//
//    private UseStateNotifyQuickHandle(String serverName) {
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
//            log.info("UseStateNotifyQuickHandle Job Start");
//            useStateNotifyQuickTask.notify();
//        } catch (Exception ex) {
//            log.error("UseStateNotifyQuickHandle Error, Message: {}", ex.getMessage(), ex);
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
