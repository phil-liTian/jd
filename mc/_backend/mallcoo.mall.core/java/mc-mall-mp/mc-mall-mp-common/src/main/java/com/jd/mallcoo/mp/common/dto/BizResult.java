package com.jd.mallcoo.mp.common.dto;

import lombok.Data;

import java.io.Serializable;

/**
 * 通用业务结果
 * 对应 .NET: BizResult
 */
@Data
public class BizResult<T> implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 是否成功
     */
    private boolean success;

    /**
     * 消息
     */
    private String message;

    /**
     * 数据
     */
    private T data;

    /**
     * 代码
     */
    private int code;

    public BizResult() {
    }

    public BizResult(boolean success, String message) {
        this.success = success;
        this.message = message;
    }

    public BizResult(boolean success, String message, T data) {
        this.success = success;
        this.message = message;
        this.data = data;
    }

    public static <T> BizResult<T> success() {
        return new BizResult<>(true, "操作成功");
    }

    public static <T> BizResult<T> success(T data) {
        return new BizResult<>(true, "操作成功", data);
    }

    public static <T> BizResult<T> success(String message, T data) {
        return new BizResult<>(true, message, data);
    }

    public static <T> BizResult<T> fail() {
        return new BizResult<>(false, "操作失败");
    }

    public static <T> BizResult<T> fail(String message) {
        return new BizResult<>(false, message);
    }

    public static <T> BizResult<T> fail(int code, String message) {
        BizResult<T> result = new BizResult<>(false, message);
        result.setCode(code);
        return result;
    }
}
