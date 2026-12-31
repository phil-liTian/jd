package com.jd.mallcoo.common.utils;

import java.util.function.Consumer;
import java.util.function.Supplier;

public abstract class BranchUtil {

    /**
     * 条件为true时执行操作
     *
     * @param condition  条件
     * @param trueAction 条件为true时执行的操作
     */
    public static void whenTrue(boolean condition, Runnable trueAction) {
        if (condition) {
            trueAction.run();
        }
    }

    /**
     * 根据条件执行不同操作
     *
     * @param condition   条件
     * @param trueAction  条件为true时执行的操作
     * @param falseAction 条件为false时执行的操作
     */
    public static void branchExecute(boolean condition, Runnable trueAction, Runnable falseAction) {
        if (condition) {
            trueAction.run();
        } else {
            falseAction.run();
        }
    }

    /**
     * 条件为true时消费值
     *
     * @param condition  条件
     * @param trueAction 条件为true时执行的操作
     * @param value      要消费的值
     */
    public static <T> void consumeIfTrue(boolean condition, Consumer<T> trueAction, T value) {
        if (condition) {
            trueAction.accept(value);
        }
    }

    /**
     * 根据条件消费值
     *
     * @param condition   条件
     * @param trueAction  条件为true时执行的操作
     * @param falseAction 条件为false时执行的操作
     * @param value       要消费的值
     */
    public static <T> void branchConsume(boolean condition, Consumer<T> trueAction, Consumer<T> falseAction, T value) {
        if (condition) {
            trueAction.accept(value);
        } else {
            falseAction.accept(value);
        }
    }

    /**
     * 根据条件获取不同结果
     *
     * @param condition     条件
     * @param trueSupplier  条件为true时执行的操作
     * @param falseSupplier 条件为false时执行的操作
     * @return 执行结果
     */
    public static <R> R branchSupply(boolean condition, Supplier<R> trueSupplier, Supplier<R> falseSupplier) {
        return condition ? trueSupplier.get() : falseSupplier.get();
    }

    /**
     * 条件为true时获取结果
     *
     * @param condition    条件
     * @param trueSupplier 条件为true时执行的操作
     * @return 执行结果，条件为false时返回null
     */
    public static <R> R supplyIfTrue(boolean condition, Supplier<R> trueSupplier) {
        return condition ? trueSupplier.get() : null;
    }

    /**
     * 处理可为null的布尔值条件
     *
     * @param condition   布尔值条件（可为null）
     * @param trueAction  条件为true时执行的操作
     * @param falseAction 条件为false或null时执行的操作
     */
    public static void handleNullableBoolean(Boolean condition, Runnable trueAction, Runnable falseAction) {
        if (condition == null) {
            falseAction.run();
        } else if (condition) {
            trueAction.run();
        } else {
            falseAction.run();
        }
    }

    /**
     * 处理可为null的布尔值条件
     *
     * @param condition  布尔值条件（可为null）
     * @param trueAction 条件为true时执行的操作
     */
    public static void executeIfBooleanTrue(Boolean condition, Runnable trueAction) {
        if (Boolean.TRUE.equals(condition)) {
            trueAction.run();
        }
    }
}