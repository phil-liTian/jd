package com.jd.mallcoo.common.utils;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.exception.BizException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.util.function.Consumer;
import java.util.function.Function;

/**
 * Try-Catch 工具类
 */
public class TryUtil {

    private static final Logger logger = LoggerFactory.getLogger(TryUtil.class);

    /**
     * 执行无返回值操作
     */
    public static void run(UncheckedRunnable runnable) {
        run(runnable, null);
    }

    /**
     * 执行无返回值操作，带异常处理
     */
    public static void run(UncheckedRunnable runnable, Consumer<Exception> exceptionHandler) {
        try {
            runnable.run();
        } catch (Exception e) {
            logger.error(e.getMessage(), e);
            if (exceptionHandler != null) {
                exceptionHandler.accept(e);
            } else {
                throw new RuntimeException(e);
            }
        }
    }

    /**
     * 执行有返回值操作
     */
    public static <T> T supply(UncheckedSupplier<T> supplier) {
        return supply(supplier, null);
    }

    /**
     * 执行有返回值操作，带异常处理
     */
    public static <T> T supply(UncheckedSupplier<T> supplier, Function<Exception, T> exceptionHandler) {
        try {
            return supplier.get();
        } catch (Exception e) {
            logger.error(e.getMessage(), e);
            if (exceptionHandler != null) {
                return exceptionHandler.apply(e);
            }
            throw new RuntimeException(e);
        }
    }

    /**
     * 执行有返回值操作，带默认值
     */
    public static <T> T supplyWithDefault(UncheckedSupplier<T> supplier, T defaultValue) {
        return supply(supplier, e -> defaultValue);
    }

    public static <T> T supplyWithSpecificException(UncheckedSupplier<T> supplier,
                                                    Class<? extends Exception> exceptionClass,
                                                    Function<Exception, T> specificHandler,
                                                    Function<Exception, T> defaultHandler) {
        try {
            return supplier.get();
        } catch (Exception e) {
            logger.error(e.getMessage(), e);
            if (exceptionClass.isInstance(e)) {
                if (specificHandler != null) {
                    return specificHandler.apply(e);
                }
            } else {
                if (defaultHandler != null) {
                    return defaultHandler.apply(e);
                }
            }
            throw new RuntimeException(e);
        }
    }

    public static <T> T supplyWithSpecificException(UncheckedSupplier<T> supplier,
                                                    Class<? extends Exception> exceptionClass,
                                                    Function<Exception, T> specificHandler) {
        try {
            return supplier.get();
        } catch (Exception e) {
            logger.error(e.getMessage(), e);
            if (exceptionClass.isInstance(e)) {
                if (specificHandler != null) {
                    return specificHandler.apply(e);
                }
            }
            throw new RuntimeException(e);
        }
    }

    public static <T> T supplyWithSpecificException(UncheckedSupplier<T> supplier,
                                                    Class<? extends Exception> exceptionClass,
                                                    RuntimeException exceptionToThrow) {
        try {
            return supplier.get();
        } catch (Exception e) {
            logger.error(e.getMessage(), e);
            if (exceptionClass.isInstance(e)) {
                throw exceptionToThrow;
            }
            throw new RuntimeException(e);
        }
    }

    public static <T> T supplyWithSpecificException(UncheckedSupplier<T> supplier,
                                                    Class<? extends Exception> exceptionClass,
                                                    CodeEnum codeEnum) {
        try {
            return supplier.get();
        } catch (Exception e) {
            logger.error(e.getMessage(), e);
            if (exceptionClass.isInstance(e)) {
                throw new BizException(codeEnum);
            }
            throw new RuntimeException(e);
        }
    }

    public static <T> T supplyWithSpecificExceptionWithDefault(UncheckedSupplier<T> supplier,
                                                               Class<? extends Exception> exceptionClass,
                                                               T defaultValue) {
        return supplyWithSpecificException(supplier, exceptionClass, e -> defaultValue);
    }

    /**
     * 静默执行（忽略异常）
     */
    public static void runQuietly(UncheckedRunnable runnable) {
        run(runnable, e -> {
        });
    }

    /**
     * 静默执行（忽略异常，返回默认值）
     */
    public static <T> T supplyQuietly(UncheckedSupplier<T> supplier, T defaultValue) {
        return supply(supplier, e -> defaultValue);
    }

    /**
     * 重试执行
     */
    public static <T> T retry(UncheckedSupplier<T> supplier, int maxAttempts, long delayMillis) {
        Exception lastException = null;

        for (int attempt = 1; attempt <= maxAttempts; attempt++) {
            try {
                return supplier.get();
            } catch (Exception e) {
                logger.error(e.getMessage(), e);
                lastException = e;
                if (attempt < maxAttempts) {
                    try {
                        Thread.sleep(delayMillis);
                    } catch (InterruptedException ie) {
                        Thread.currentThread().interrupt();
                        throw new RuntimeException(ie);
                    }
                }
            }
        }

        throw new RuntimeException("Failed after " + maxAttempts + " attempts", lastException);
    }

    /**
     * 无受检异常的 Runnable
     */
    @FunctionalInterface
    public interface UncheckedRunnable {
        void run() throws Exception;
    }

    /**
     * 无受检异常的 Supplier
     */
    @FunctionalInterface
    public interface UncheckedSupplier<T> {
        T get() throws Exception;
    }
}