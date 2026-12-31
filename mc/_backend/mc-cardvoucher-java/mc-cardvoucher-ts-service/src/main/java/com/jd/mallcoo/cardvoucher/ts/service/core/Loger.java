package com.jd.mallcoo.cardvoucher.ts.service.core;

import lombok.extern.slf4j.Slf4j;
import org.slf4j.MDC;
import org.springframework.stereotype.Component;

import java.util.UUID;

/**
 * 日志工具类
 * 对应 C#: Mc.CardVoucher.TaskService.Core.Loger
 */
@Slf4j
@Component
public class Loger {

    private static final Lazy<Loger> LAZY = new Lazy<>(Loger::new);



    private Loger() {
    }

    /**
     * 获取追踪ID
     *
     * @return 追踪ID
     */
    public String getTraceId() {
        String traceId = MDC.get("traceId");
        if (traceId == null || traceId.isEmpty()) {
            traceId = UUID.randomUUID().toString().replace("-", "");
        }
        return traceId;
    }

    /**
     * 记录信息日志
     *
     * @param message 日志消息
     */
    public void logInfo(String message) {
        log.info("[{}] {}", getTraceId(), message);
    }

    /**
     * 记录调试日志
     *
     * @param message 日志消息
     */
    public void logDebug(String message) {
        log.debug("[{}] {}", getTraceId(), message);
    }

    /**
     * 记录错误日志
     *
     * @param message 日志消息
     * @param ex      异常
     */
    public void logError(String message, Exception ex) {
        StringBuilder sb = new StringBuilder(message);
        if (ex != null) {
            sb.append("\r\n").append(ex.getStackTrace());
            if (ex.getCause() != null) {
                sb.append("\r\n内部错误：").append(ex.getCause().getMessage())
                  .append("\r\n").append(ex.getCause().getStackTrace());
            }
        }
        log.error("[{}] {}", getTraceId(), sb.toString());
    }

    /**
     * 记录错误日志
     *
     * @param message 日志消息
     */
    public void logError(String message) {
        log.error("[{}] {}", getTraceId(), message);
    }

    /**
     * 延迟加载帮助类
     */
    private static class Lazy<T> {
        private volatile T instance;
        private final java.util.function.Supplier<T> supplier;

        Lazy(java.util.function.Supplier<T> supplier) {
            this.supplier = supplier;
        }

        T get() {
            if (instance == null) {
                synchronized (this) {
                    if (instance == null) {
                        instance = supplier.get();
                    }
                }
            }
            return instance;
        }
    }
}
