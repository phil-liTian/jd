//package com.jd.mallcoo.cardvoucher.taskservice.makeupcouponinfo;
//
//import com.jd.mallcoo.cardvoucher.entity.task.CouponUserComplementTask;
//import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponUserComplementTaskRepository;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
//import java.util.function.Supplier;
//
///**
// * 卡券用户信息补全任务 - 快速补全最新数据
// * 对应 C#: QuickCouponUserComplementTask
// */
//@Slf4j
//@Component
//public class QuickCouponUserComplementTask {
//
//    private static final Lazy<QuickCouponUserComplementTask> LAZY = new Lazy<>(() -> new QuickCouponUserComplementTask("卡券用户信息补全任务 - 快速补全"));
//
//    public static QuickCouponUserComplementTask getInstance() {
//        return LAZY.getInstance();
//    }
//
//    @Autowired
//    private CouponUserComplementTaskRepository couponUserComplementTaskRepository;
//
//    @Autowired
//    private CouponUserComplementTask couponUserComplementTask;
//
//    /**
//     * 当前执行到的任务最大ID
//     */
//    private long maxTaskId;
//
//    private QuickCouponUserComplementTask(String serviceName) {
//    }
//
//    /**
//     * 快速处理券用户补全任务
//     */
//    public void quickMcutProcess() {
//        // 取最新一条任务，从此任务往后快速补全
//        if (maxTaskId <= 0) {
//            CouponUserComplementTask task = couponUserComplementTaskRepository.getPendingLatestOne();
//            if (task != null) {
//                maxTaskId = task.getId();
//            }
//        }
//        if (maxTaskId <= 0) {
//            log.info("QuickCouponUserComplementTask, MaxTaskID is {}", maxTaskId);
//            return;
//        }
//
//        long preMaxTaskId = couponUserComplementTask.mcutProcess(maxTaskId);
//
//        if (preMaxTaskId > maxTaskId) {
//            maxTaskId = preMaxTaskId;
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
