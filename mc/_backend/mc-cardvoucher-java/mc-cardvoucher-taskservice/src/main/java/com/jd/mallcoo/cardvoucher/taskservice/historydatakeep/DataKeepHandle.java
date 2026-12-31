//package com.jd.mallcoo.cardvoucher.taskservice.historydatakeep;
//
//
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
//import java.time.Duration;
//import java.util.function.Supplier;
//
///**
// * 历史数据留存切割Task
// * 对应 C#: DataKeepHandle
// */
//@Slf4j
//@Component
//public class DataKeepHandle extends TaskHandle {
//
//    private static final Lazy<DataKeepHandle> LAZY = new Lazy<>(() -> new DataKeepHandle("历史数据留存切割Task"));
//
//    public static DataKeepHandle getInstance() {
//        return LAZY.getInstance();
//    }
//
//    @Autowired
//    private DataKeepService dataKeepService;
//
//    /**
//     * 构造函数
//     *
//     * @param serviceName 服务名称
//     */
//    private DataKeepHandle(String serviceName) {
//        super(serviceName);
//        this.isFirst.set(false);
//    }
//
//    @Override
//    protected Duration getInterval() {
//        // 从配置中获取，这里使用默认值
//        return Duration.ofSeconds(300);
//    }
//
//    @Override
//    protected Runnable getProcessWorkRunnable() {
//        return this::keepWork;
//    }
//
//    /**
//     * 切割数据并留存任务
//     */
//    private void keepWork() {
//        try {
//            log.info("DataKeepHandle Job Start");
//            dataKeepService.work();
//        } catch (Exception ex) {
//            log.error("DataKeepHandle Error, Message: {}", ex.getMessage(), ex);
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
