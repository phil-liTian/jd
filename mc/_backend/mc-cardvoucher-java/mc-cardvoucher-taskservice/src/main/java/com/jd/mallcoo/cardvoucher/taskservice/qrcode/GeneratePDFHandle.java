//package com.jd.mallcoo.cardvoucher.taskservice.qrcode;
//
//import com.jd.mallcoo.cardvoucher.mp.service.smallticketqrcode.GeneratePDFService;
//import com.jd.mallcoo.cardvoucher.ts.service.core.TaskHandle;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
//import java.time.Duration;
//import java.util.function.Supplier;
//
///**
// * PDF生成任务Handle
// * 对应 C#: GeneratePDFHandle
// */
//@Slf4j
//@Component
//public class GeneratePDFHandle extends TaskHandle {
//
//    private static final Lazy<GeneratePDFHandle> LAZY = new Lazy<>(() -> new GeneratePDFHandle("GeneratePDF"));
//
//    public static GeneratePDFHandle getInstance() {
//        return LAZY.getInstance();
//    }
//
//    @Autowired
//    private GeneratePDFService generatePDFService;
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
//    private GeneratePDFHandle(String serverName) {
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
//        return this::processResetAwardData;
//    }
//
//    /**
//     * 调用方法
//     */
//    public void processResetAwardData() {
//        try {
//            generatePDFService.start();
//        } catch (Exception ex) {
//            log.error("GeneratePDFHandle process error", ex);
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
