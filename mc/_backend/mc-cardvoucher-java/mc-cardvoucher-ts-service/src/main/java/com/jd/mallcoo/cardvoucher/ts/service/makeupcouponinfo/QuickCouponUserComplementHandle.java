//package com.jd.mallcoo.cardvoucher.ts.service.makeupcouponinfo;
//
//import com.jd.mallcoo.cardvoucher.ts.service.makeupcouponinfo.QuickCouponUserComplementTask;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.scheduling.annotation.Scheduled;
//import org.springframework.stereotype.Component;
//
///**
// * 卡券用户信息补全任务 - 快速补全最新数据
// * 对应 C#: Mc.CardVoucher.TaskService.MakeUpCouponInfo.QuickCouponUserComplementHandle
// */
//@Slf4j
//@Component
//public class QuickCouponUserComplementHandle {
//
//    private static final Lazy<QuickCouponUserComplementHandle> INSTANCE = new Lazy<>(() ->
//        new QuickCouponUserComplementHandle("【券信息中缺失的用户信息补偿【快速补偿最新】】"));
//
//    private final String serverName;
//    private volatile boolean isFirst = true;
//
//    @Autowired
//    private QuickCouponUserComplementTask quickCouponUserComplementTask;
//
//    private QuickCouponUserComplementHandle(String serverName) {
//        this.serverName = serverName;
//        this.isFirst = false;
//    }
//
//    public static QuickCouponUserComplementHandle getInstance() {
//        return INSTANCE.get();
//    }
//
//    /**
//     * 执行卡券用户信息快速补全任务
//     */
//    @Scheduled(fixedDelayString = "${task.quickMakeCouponUserTaskTime:300000}")
//    public void executeTask() {
//        if (isFirst) {
//            isFirst = false;
//            return;
//        }
//        makeUpCoupleWithUserMessage();
//    }
//
//    /**
//     * 执行补偿券信息中的用户信息【快速补偿】
//     */
//    private void makeUpCoupleWithUserMessage() {
//        try {
//            log.info("QuickCouponUserComplementHandle Job Start");
//            quickCouponUserComplementTask.quickMCUTProcess();
//        } catch (Exception ex) {
//            log.error("QuickCouponUserComplementHandle Error，Message：{}", ex.getMessage(), ex);
//        }
//    }
//
//    /**
//     * 延迟加载帮助类
//     */
//    private static class Lazy<T> {
//        private volatile T instance;
//        private final java.util.function.Supplier<T> supplier;
//
//        Lazy(java.util.function.Supplier<T> supplier) {
//            this.supplier = supplier;
//        }
//
//        T get() {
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
