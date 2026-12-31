//package com.jd.mallcoo.cardvoucher.taskservice.updatejoin;
//
//import com.jd.mallcoo.cardvoucher.ts.service.core.TaskHandle;
//import com.jd.mallcoo.cardvoucher.ts.service.taskr.RuleEditJoinPartService;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Component;
//
//import java.time.Duration;
//import java.util.function.Supplier;
//
///**
// * 券模板变更适用商场任务
// * 对应 C#: RuleEditJoinPartHandle
// */
//@Slf4j
//@Component
//public class RuleEditJoinPartHandle extends TaskHandle {
//
//    private static final Lazy<RuleEditJoinPartHandle> LAZY = new Lazy<>(() -> new RuleEditJoinPartHandle("【券模板变更适用商场任务】"));
//
//    public static RuleEditJoinPartHandle getInstance() {
//        return LAZY.getInstance();
//    }
//
//    @Autowired
//    private RuleEditJoinPartService ruleEditJoinPartService;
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
//    private RuleEditJoinPartHandle(String serverName) {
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
//        return this::process;
//    }
//
//    /**
//     * 调用方法
//     */
//    public void process() {
//        try {
//            ruleEditJoinPartService.start();
//        } catch (Exception ex) {
//            log.error("RuleEditJoinPartHandle Error, Message: {}", ex.getMessage(), ex);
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
