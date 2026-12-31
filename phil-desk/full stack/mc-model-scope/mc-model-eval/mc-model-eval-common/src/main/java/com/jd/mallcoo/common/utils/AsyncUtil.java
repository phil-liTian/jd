package com.jd.mallcoo.common.utils;

import cn.hutool.extra.spring.SpringUtil;

import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.Executor;
import java.util.concurrent.TimeUnit;
import java.util.function.Consumer;
import java.util.function.Supplier;
import java.util.stream.Collectors;

/**
 * 异步工具类
 *
 * @author zhangzhiyang
 * @date 2025/3/28
 */
public class AsyncUtil {

    private static volatile Executor asyncExecutor;

    private static Executor getAsyncExecutor() {
        if (asyncExecutor == null) {
            synchronized (AsyncUtil.class) {
                if (asyncExecutor == null) {
                    asyncExecutor = SpringUtil.getBean("asyncExecutor");
                }
            }
        }
        return asyncExecutor;
    }

    /**
     * 异步执行任务
     *
     * @param task 要执行的任务
     * @return CompletableFuture
     */
    public static CompletableFuture<Void> run(Runnable task) {
        return CompletableFuture.runAsync(task, getAsyncExecutor());
    }

    /**
     * 异步执行任务
     *
     * @param task     要执行的任务
     * @param executor 线程池
     * @return CompletableFuture
     */
    public static CompletableFuture<Void> run(Runnable task, Executor executor) {
        return CompletableFuture.runAsync(task, executor);
    }

    /**
     * 异步执行有返回值的任务
     *
     * @param task 供应函数
     * @return CompletableFuture
     */
    public static <T> CompletableFuture<T> supply(Supplier<T> task) {
        return CompletableFuture.supplyAsync(task, getAsyncExecutor());
    }


    /**
     * 异步执行有返回值的任务
     *
     * @param task     供应函数
     * @param executor 线程池
     * @return CompletableFuture
     */
    public static <T> CompletableFuture<T> supply(Supplier<T> task, Executor executor) {
        return CompletableFuture.supplyAsync(task, executor);
    }

    /**
     * 带回调的异步执行
     *
     * @param task            任务
     * @param executor        线程池
     * @param successCallback 成功回调
     * @param errorCallback   异常回调
     */
    public static <T> void runWithCallback(Runnable task, Executor executor, Consumer<T> successCallback, Consumer<Throwable> errorCallback) {
        CompletableFuture.runAsync(task, executor).thenAccept(v -> successCallback.accept(null)).exceptionally(ex -> {
            errorCallback.accept(ex);
            return null;
        });
    }

    /**
     * 批量异步执行任务
     *
     * @param tasks 任务列表
     * @return CompletableFuture列表
     */
    public static List<CompletableFuture<Void>> batchRun(List<Runnable> tasks) {
        return tasks.stream().map(AsyncUtil::run).collect(Collectors.toList());
    }

    /**
     * 批量异步执行任务
     *
     * @param tasks    任务列表
     * @param executor 线程池
     * @return CompletableFuture列表
     */
    public static List<CompletableFuture<Void>> batchRun(List<Runnable> tasks, Executor executor) {
        return tasks.stream().map(task -> CompletableFuture.runAsync(task, executor)).collect(Collectors.toList());
    }

    /**
     * 批量异步执行任务
     *
     * @param tasks 任务列表
     * @return CompletableFuture列表
     */
    public static <T> List<CompletableFuture<T>> batchSupply(List<Supplier<T>> tasks) {
        return tasks.stream().map(AsyncUtil::supply).collect(Collectors.toList());
    }

    /**
     * 批量异步执行任务
     *
     * @param tasks    任务列表
     * @param executor 线程池
     * @return CompletableFuture列表
     */
    public static <T> List<CompletableFuture<T>> batchSupply(List<Supplier<T>> tasks, Executor executor) {
        return tasks.stream().map(task -> CompletableFuture.supplyAsync(task, executor)).collect(Collectors.toList());
    }

    /**
     * 带超时的异步执行
     *
     * @param task    任务
     * @param timeout 超时时间
     * @param unit    时间单位
     * @return CompletableFuture
     */
    public static CompletableFuture<Void> runWithTimeout(Runnable task, Long timeout, TimeUnit unit) {
        return run(task).orTimeout(timeout, unit);
    }

    /**
     * 带超时的异步执行
     *
     * @param task    任务
     * @param timeout 超时时间
     * @param unit    时间单位
     * @return CompletableFuture
     */
    public static <T> CompletableFuture<T> supplyWithTimeout(Supplier<T> task, Long timeout, TimeUnit unit) {
        return supply(task).orTimeout(timeout, unit);
    }

    /**
     * 带超时的异步执行
     *
     * @param task    任务
     * @param timeout 超时时间
     * @param unit    时间单位
     * @return CompletableFuture
     */
    public static <T> T executeSupplyWithTimeout(Supplier<T> task, Long timeout, TimeUnit unit) {
        return supply(task).orTimeout(timeout, unit).join();
    }

    /**
     * 带超时的异步执行
     *
     * @param task    任务
     * @param timeout 超时时间
     * @param unit    时间单位
     * @return CompletableFuture
     */
    public static <T> T executeWithFixedTimeout(Supplier<T> task, Long timeout, TimeUnit unit, T defaultValue) {
        return supply(task).orTimeout(timeout, unit).exceptionally(ex -> {
            if (ex instanceof Exception) {
                return defaultValue;
            }
            return null;
        }).join();
    }

    /**
     * 带超时的异步执行
     *
     * @param task    任务
     * @param timeout 超时时间
     * @param unit    时间单位
     * @return CompletableFuture
     */
    public static <T> T executeWithDynamicTimeout(Supplier<T> task, Long timeout, TimeUnit unit, Supplier<? extends T> defaultSupplier) {
        return supply(task).orTimeout(timeout, unit).exceptionally(ex -> {
            if (ex instanceof Exception) {
                return defaultSupplier.get();
            }
            return null;
        }).join();
    }

    public static void allOfJoin(CompletableFuture<?>... futures) {
        CompletableFuture.allOf(futures).join();
    }

}
