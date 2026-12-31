//package com.jd.mallcoo.cardvoucher.taskservice.qrcode;
//
//import com.jd.mallcoo.cardvoucher.ts.service.core.TaskHandle;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.stereotype.Component;
//
//import java.time.Duration;
//import java.util.function.Supplier;
//
///**
// * 回调临时带参二维码服务
// * 对应 C#: CallBackQrCodeHandle
// */
//@Slf4j
//@Component
//public class CallBackQrCodeHandle extends TaskHandle {
//
//    private static final Lazy<CallBackQrCodeHandle> LAZY = new Lazy<>(() -> new CallBackQrCodeHandle("【回调临时带参二维码服务】"));
//
//    public static CallBackQrCodeHandle getInstance() {
//        return LAZY.getInstance();
//    }
//
//    /**
//     * 调用时间点
//     */
//    private Duration[] taskTimes;
//
//    /**
//     * 构造函数
//     *
//     * @param serverName 服务名称
//     */
//    private CallBackQrCodeHandle(String serverName) {
//        super(serverName);
//    }
//
//    @Override
//    protected Duration getInterval() {
//        // 从配置中获取，这里使用默认值
//        return Duration.ofMillis(5000);
//    }
//
//    @Override
//    protected Runnable getProcessWorkRunnable() {
//        return this::processGenerateQrCodeData;
//    }
//
//    /**
//     * 调用方法
//     */
//    public void processGenerateQrCodeData() {
//        try {
//            // CallBackQRCodeService 调用
//            log.info("回调临时带参二维码任务开始执行");
//            // TODO: 实现回调二维码服务调用
//            // CallBackQRCodeService es = new CallBackQRCodeService();
//            // es.invok();
//        } catch (Exception ex) {
//            log.error("CallBackQrCodeHandle Error", ex);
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
