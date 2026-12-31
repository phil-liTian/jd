//package com.jd.mallcoo.cardvoucher.taskservice.expired;
//
//import com.jd.mallcoo.cardvoucher.ts.service.core.TaskHandle;
//import com.jd.mallcoo.cardvoucher.ts.service.expired.CouponExpiredTask;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
//import java.time.Duration;
//import java.util.function.Supplier;
//
///**
// * 券过期服务
// * 对应 C#: CouponExpiredHandle
// */
//@Slf4j
//@Component
//public class CouponExpiredHandle extends TaskHandle {
//
//    private static final Lazy<CouponExpiredHandle> LAZY = new Lazy<>(() -> new CouponExpiredHandle("【券自动过期服务】"));
//
//    public static CouponExpiredHandle getInstance() {
//        return LAZY.getInstance();
//    }
//
//    @Autowired
//    private CouponExpiredTask couponExpiredTask;
//
//    /**
//     * 构造函数
//     *
//     * @param serverName 服务名称
//     */
//    private CouponExpiredHandle(String serverName) {
//        super(serverName);
//        this.isFirst.set(false);
//    }
//
//    @Override
//    protected Duration getInterval() {
//        // 从配置中获取，这里使用默认值
//        return Duration.ofSeconds(60);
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
//            log.info("CouponExpiredHandle Job Start");
//            couponExpiredTask.expire();
//        } catch (Exception ex) {
//            log.error("CouponExpiredHandle Error, Message: {}", ex.getMessage(), ex);
//        }
//    }
//
//    /**
//     * 延迟初始化holder
//     */
//    private static class Lazy<T> {
//        private volatile T instance;
//        private final Supplier<T> supplier;
//
//        Lazy(Supplier<T> supplier) {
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
