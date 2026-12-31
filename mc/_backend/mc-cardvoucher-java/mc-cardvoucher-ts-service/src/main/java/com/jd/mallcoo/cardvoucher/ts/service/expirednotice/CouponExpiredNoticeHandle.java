//package com.jd.mallcoo.cardvoucher.ts.service.expirednotice;
//
//import com.jd.mallcoo.cardvoucher.ts.service.expirednotice.CouponExpiredNoticeService;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.scheduling.annotation.Scheduled;
//import org.springframework.stereotype.Component;
//
//import java.time.LocalTime;
//import java.time.format.DateTimeFormatter;
//
///**
// * 券过期通知相关业务系统任务
// * 对应 C#: Mc.CardVoucher.TaskService.ExpiredNotice.CouponExpiredNoticeHandle
// */
//@Slf4j
//@Component
//public class CouponExpiredNoticeHandle {
//
//    private static final Lazy<CouponExpiredNoticeHandle> INSTANCE = new Lazy<>(() ->
//        new CouponExpiredNoticeHandle("CouponExpiredNoticeTask"));
//
//    private final String serverName;
//    private volatile boolean isFirst = true;
//
//    @Value("${task.couponExpiredNoticeStartTime:00:01}")
//    private String startTimeStr;
//
//    @Value("${task.couponExpiredNoticeEndTime:02:00}")
//    private String endTimeStr;
//
//    @Autowired
//    private CouponExpiredNoticeService couponExpiredNoticeService;
//
//    private CouponExpiredNoticeHandle(String serverName) {
//        this.serverName = serverName;
//        this.isFirst = false;
//    }
//
//    public static CouponExpiredNoticeHandle getInstance() {
//        return INSTANCE.get();
//    }
//
//    /**
//     * 执行券过期通知任务
//     */
//    @Scheduled(fixedDelayString = "${task.couponExpiredNoticeTime:60000}")
//    public void executeTask() {
//        if (isFirst) {
//            isFirst = false;
//            return;
//        }
//        expiredNoticeWork();
//    }
//
//    /**
//     * 券过期通知工作
//     */
//    private void expiredNoticeWork() {
//        try {
//            // TODO 应运维要求，临时限制不执行任务的时间段（团购退款单压力太大）
//            LocalTime nowTime = LocalTime.now();
//            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("HH:mm");
//            LocalTime startTime = LocalTime.parse(startTimeStr, formatter);
//            LocalTime endTime = LocalTime.parse(endTimeStr, formatter);
//
//            if (nowTime.isAfter(startTime) && nowTime.isBefore(endTime)) {
//                log.info("非推送时段不做推送{} - {}", startTimeStr, endTimeStr);
//                return;
//            }
//
//            log.info("CouponExpiredNoticeHandle Job Start");
//            couponExpiredNoticeService.work();
//        } catch (Exception ex) {
//            log.error("CouponExpiredNoticeHandle Error，Message：{}", ex.getMessage(), ex);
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
