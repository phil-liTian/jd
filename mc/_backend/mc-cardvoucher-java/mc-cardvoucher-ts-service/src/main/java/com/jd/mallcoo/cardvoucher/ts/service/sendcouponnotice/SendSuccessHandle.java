//package com.jd.mallcoo.cardvoucher.ts.service.sendcouponnotice;
//
//import com.jd.mallcoo.cardvoucher.ts.service.sendcouponinform.SendSuccessService;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.scheduling.annotation.Scheduled;
//import org.springframework.stereotype.Component;
//
///**
// * 券成功领取通知推送
// * 对应 C#: Mc.CardVoucher.TaskService.SendCouponNotice.SendSuccessHandle
// */
//@Slf4j
//@Component
//public class SendSuccessHandle {
//
//    private static final Lazy<SendSuccessHandle> INSTANCE = new Lazy<>(() ->
//        new SendSuccessHandle("【券成功领取 消息推送】"));
//
//    private final String serverName;
//    private volatile boolean isFirst = true;
//
//    @Autowired
//    private SendSuccessService sendSuccessService;
//
//    private SendSuccessHandle(String serverName) {
//        this.serverName = serverName;
//        this.isFirst = false;
//    }
//
//    public static SendSuccessHandle getInstance() {
//        return INSTANCE.get();
//    }
//
//    /**
//     * 执行券成功领取消息推送任务
//     * 使用配置的时间间隔调度
//     */
//    @Scheduled(fixedDelayString = "${task.sendCouponNoticeTime:60000}")
//    public void executeTask() {
//        if (isFirst) {
//            isFirst = false;
//            return;
//        }
//        sendSuccessWork();
//    }
//
//    /**
//     * 券成功领取消息推送
//     */
//    private void sendSuccessWork() {
//        try {
//            log.info("SendSuccessHandle Job Start");
//            sendSuccessService.send();
//        } catch (Exception ex) {
//            log.error("SendSuccessHandle Error，Message：{}", ex.getMessage(), ex);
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
