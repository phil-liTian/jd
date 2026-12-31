//package com.jd.mallcoo.cardvoucher.ts.service.deleteexpfile;
//
//import com.jd.mallcoo.cardvoucher.ts.service.deleteexpfile.DeleteExpFileService;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.scheduling.annotation.Scheduled;
//import org.springframework.stereotype.Component;
//
//import java.time.LocalTime;
//import java.time.format.DateTimeFormatter;
//import java.util.Arrays;
//import java.util.Comparator;
//import java.util.List;
//import java.util.stream.Collectors;
//
///**
// * 删除过期导出文件服务
// * 对应 C#: Mc.CardVoucher.TaskService.DeleteExpFile.DeleteExpFileHandle
// */
//@Slf4j
//@Component
//public class DeleteExpFileHandle {
//
//    private static final Lazy<DeleteExpFileHandle> INSTANCE = new Lazy<>(() ->
//        new DeleteExpFileHandle("【删除过期导出文件服务】"));
//
//    private final String serverName;
//    private List<LocalTime> taskTimes;
//
//    @Value("${task.taskTimes:00:00,12:00}")
//    private String taskTimesConfig;
//
//    @Autowired
//    private DeleteExpFileService deleteExpFileService;
//
//    private DeleteExpFileHandle(String serverName) {
//        this.serverName = serverName;
//    }
//
//    public static DeleteExpFileHandle getInstance() {
//        return INSTANCE.get();
//    }
//
//    /**
//     * 初始化任务时间点
//     */
//    @jakarta.annotation.PostConstruct
//    public void init() {
//        String[] timeArray = taskTimesConfig.split(",");
//        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("HH:mm");
//        taskTimes = Arrays.stream(timeArray)
//            .map(t -> LocalTime.parse(t.trim(), formatter))
//            .sorted(Comparator.naturalOrder())
//            .collect(Collectors.toList());
//    }
//
//    /**
//     * 获取执行间隔（毫秒）
//     * 动态计算到下一个任务时间点的间隔
//     */
//    private long getIntervalMilliseconds() {
//        LocalTime now = LocalTime.now();
//        for (LocalTime taskTime : taskTimes) {
//            if (now.isBefore(taskTime)) {
//                return java.time.Duration.between(now, taskTime).toMillis();
//            }
//        }
//        // 如果今天的时间都过了，则计算到明天第一个时间点的间隔
//        LocalTime firstTime = taskTimes.get(0);
//        return java.time.Duration.between(now, firstTime).plusHours(24).toMillis();
//    }
//
//    /**
//     * 定时执行删除过期导出文件任务
//     */
//    @Scheduled(fixedDelayString = "${task.deleteExpFileInterval:3600000}")
//    public void executeTask() {
//        processCouponExpiredPush();
//    }
//
//    /**
//     * 删除过期导出文件处理方法
//     */
//    public void processCouponExpiredPush() {
//        try {
//            log.info("{} 任务开始执行", serverName);
//            deleteExpFileService.start();
//        } catch (Exception ex) {
//            log.error("{} 执行失败: {}", serverName, ex.getMessage(), ex);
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
