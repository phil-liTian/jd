package com.jd.mallcoo.cardvoucher.ts.service.util;

import lombok.extern.slf4j.Slf4j;
import org.slf4j.MDC;
import org.springframework.stereotype.Component;

import java.util.UUID;

/**
 * Nlog 日志工具类
 * 对应 C#: LogUtil
 */
@Slf4j
@Component
public class LogUtil {

    private static final String TRACE_ID_KEY = "traceId";

    /**
     * 获取TraceId
     *
     * @return TraceId
     */
    public String getTraceId() {
        String traceId = "";
        try {
            traceId = MDC.get(TRACE_ID_KEY);
        } catch (Exception ex) {
            // 忽略异常
        }

        if (traceId == null || traceId.isEmpty()) {
            traceId = UUID.randomUUID().toString().replace("-", "");
        }
        return traceId;
    }

    /**
     * 记录Info日志
     *
     * @param message 日志消息
     * @param traceId 跟踪ID
     */
    public void logInfo(String message, String traceId) {
        if (traceId != null && !traceId.isEmpty()) {
            MDC.put(TRACE_ID_KEY, traceId);
        }
        try {
            log.info(message);
        } finally {
            if (traceId != null && !traceId.isEmpty()) {
                MDC.remove(TRACE_ID_KEY);
            }
        }
    }

    /**
     * 记录Info日志（无traceId）
     *
     * @param message 日志消息
     */
    public void logInfo(String message) {
        log.info(message);
    }

    /**
     * 记录Debug日志
     *
     * @param message 日志消息
     * @param traceId 跟踪ID
     */
    public void logDebug(String message, String traceId) {
        if (traceId != null && !traceId.isEmpty()) {
            MDC.put(TRACE_ID_KEY, traceId);
        }
        try {
            log.debug(message);
        } finally {
            if (traceId != null && !traceId.isEmpty()) {
                MDC.remove(TRACE_ID_KEY);
            }
        }
    }

    /**
     * 记录Debug日志（无traceId）
     *
     * @param message 日志消息
     */
    public void logDebug(String message) {
        log.debug(message);
    }

    /**
     * 记录Error日志
     *
     * @param message 日志消息
     * @param ex      异常
     * @param traceId 跟踪ID
     */
    public void logError(String message, Exception ex, String traceId) {
        if (traceId != null && !traceId.isEmpty()) {
            MDC.put(TRACE_ID_KEY, traceId);
        }
        try {
            StringBuilder errorMessage = new StringBuilder(message);
            if (ex != null) {
                errorMessage.append("\r\n").append(ex.getStackTrace());
                if (ex.getCause() != null) {
                    errorMessage.append("\r\n内部错误：").append(ex.getCause().getMessage())
                            .append("\r\n").append(ex.getCause().getStackTrace());
                }
            }
            log.error(errorMessage.toString(), ex);
        } finally {
            if (traceId != null && !traceId.isEmpty()) {
                MDC.remove(TRACE_ID_KEY);
            }
        }
    }

    /**
     * 记录Error日志（无异常）
     *
     * @param message 日志消息
     * @param traceId 跟踪ID
     */
    public void logError(String message, String traceId) {
        if (traceId != null && !traceId.isEmpty()) {
            MDC.put(TRACE_ID_KEY, traceId);
        }
        try {
            log.error(message);
        } finally {
            if (traceId != null && !traceId.isEmpty()) {
                MDC.remove(TRACE_ID_KEY);
            }
        }
    }

    /**
     * 记录Error日志（无traceId）
     *
     * @param message 日志消息
     */
    public void logError(String message) {
        log.error(message);
    }

    /**
     * 记录Error日志（带异常，无traceId）
     *
     * @param message 日志消息
     * @param ex      异常
     */
    public void logError(String message, Exception ex) {
        logError(message, ex, null);
    }
}
