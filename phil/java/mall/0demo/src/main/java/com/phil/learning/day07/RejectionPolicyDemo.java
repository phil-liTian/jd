package com.phil.learning.day07;

import com.phil.learning.support.DemoSupport;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.concurrent.ArrayBlockingQueue;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.RejectedExecutionException;
import java.util.concurrent.RejectedExecutionHandler;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicReference;

/** 主动饱和一个工作线程和一个队列槽，观察四种拒绝策略的真实结果。 */
public class RejectionPolicyDemo {
    public static void main(String[] args) throws Exception {
        System.out.println("\n=== Day7 四种拒绝策略 ===");
        demonstrate("AbortPolicy", new ThreadPoolExecutor.AbortPolicy());
        demonstrate("CallerRunsPolicy", new ThreadPoolExecutor.CallerRunsPolicy());
        demonstrate("DiscardPolicy", new ThreadPoolExecutor.DiscardPolicy());
        demonstrate("DiscardOldestPolicy", new ThreadPoolExecutor.DiscardOldestPolicy());
    }

    private static void demonstrate(String name, RejectedExecutionHandler handler) throws Exception {
        CountDownLatch started = new CountDownLatch(1);
        CountDownLatch release = new CountDownLatch(1);
        List<String> ran = Collections.synchronizedList(new ArrayList<>());
        AtomicReference<String> rejectedTaskThread = new AtomicReference<>();
        AtomicReference<Throwable> failure = new AtomicReference<>();
        ThreadPoolExecutor pool = new ThreadPoolExecutor(1, 1, 0, TimeUnit.SECONDS,
                new ArrayBlockingQueue<>(1), ThreadPoolDemo.namedFactory(name), handler);
        boolean rejected = false;
        String caller = Thread.currentThread().getName();
        try {
            pool.execute(() -> {
                started.countDown();
                try { DemoSupport.await(release); ran.add("A"); }
                catch (Throwable e) { failure.set(e); }
            });
            DemoSupport.await(started);
            pool.execute(() -> ran.add("B")); // 队列中的旧任务。
            try {
                pool.execute(() -> { ran.add("C"); rejectedTaskThread.set(Thread.currentThread().getName()); });
            } catch (RejectedExecutionException expected) { rejected = true; }
        } finally {
            release.countDown();
            DemoSupport.close(pool);
        }
        DemoSupport.check(failure.get() == null, "策略示例工作线程失败：" + failure.get());
        switch (name) {
            case "AbortPolicy" -> DemoSupport.check(rejected && ran.equals(List.of("A", "B")), "Abort 结果不正确");
            case "CallerRunsPolicy" -> DemoSupport.check(!rejected && ran.equals(List.of("C", "A", "B"))
                    && caller.equals(rejectedTaskThread.get()), "CallerRuns 结果不正确");
            case "DiscardPolicy" -> DemoSupport.check(!rejected && ran.equals(List.of("A", "B")), "Discard 结果不正确");
            case "DiscardOldestPolicy" -> DemoSupport.check(!rejected && ran.equals(List.of("A", "C")), "DiscardOldest 结果不正确");
            default -> throw new IllegalArgumentException(name);
        }
        System.out.println(name + "：实际运行=" + ran + "，抛出拒绝异常=" + rejected
                + (rejectedTaskThread.get() == null ? "" : "，C 所在线程=" + rejectedTaskThread.get()));
        // 使用 execute，以免静默丢弃的 submit 任务留下永不完成的 Future。
    }
}
