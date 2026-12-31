package com.phil.learning.day11;

import org.slf4j.MDC;

/** 所有用户接口与错误响应使用同一个结构。 */
public record ApiResponse<T>(String code, String message, T data, String traceId) {
    public static <T> ApiResponse<T> success(T data) {
        return new ApiResponse<>("OK", "成功", data, MDC.get("traceId"));
    }
    public static ApiResponse<Void> error(String code, String message) {
        return new ApiResponse<>(code, message, null, MDC.get("traceId"));
    }
}
