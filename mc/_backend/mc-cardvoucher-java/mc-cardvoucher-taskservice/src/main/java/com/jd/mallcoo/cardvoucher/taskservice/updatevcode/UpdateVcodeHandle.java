//package com.jd.mallcoo.cardvoucher.taskservice.updatevcode;
//
//import com.jd.mallcoo.cardvoucher.ts.service.core.TaskHandle;
//import com.jd.mallcoo.cardvoucher.ts.service.updatevcode.UpdateVcodeService;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
//import java.time.Duration;
//import java.util.function.Supplier;
//
///**
// * 生成券VCode服务
// * 对应 C#: UpdateVcodeHandle
// */
//@Slf4j
//@Component
//public class UpdateVcodeHandle extends TaskHandle {
//
//    private static final Lazy<UpdateVcodeHandle> LAZY = new Lazy<>(() -> new UpdateVcodeHandle("【生成券VCode服务】"));
//
//    public static UpdateVcodeHandle getInstance() {
//        return LAZY.getInstance();
//    }
//
//    @Autowired
//    private UpdateVcodeService updateVcodeService;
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
//    private UpdateVcodeHandle(String serverName) {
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
//        return this::processUpdateVcode;
//    }
//
//    /**
//     * 调用方法
//     */
//    public void processUpdateVcode() {
//        try {
//            log.info("生成券VCode任务开始执行");
//            updateVcodeService.couponVcodeUpdate();
//        } catch (Exception ex) {
//            log.error("UpdateVcodeHandle Error, Message: {}", ex.getMessage(), ex);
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
