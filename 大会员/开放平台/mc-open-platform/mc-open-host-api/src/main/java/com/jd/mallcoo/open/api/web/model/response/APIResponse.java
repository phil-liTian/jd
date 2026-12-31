package com.jd.mallcoo.open.api.web.model.response;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 接口结果返回
 * @param <T> 返回数据类型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class APIResponse<T> {

    /**
     * 返回状态
     */
    private int code;

    /**
     * 返回状态描述
     */
    private String message;

    /**
     * 返回数据
     */
    private T data;

    public APIResponse(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public static <T> APIResponse<T> success(T data) {
        return new APIResponse<>(1, "成功", data);
    }

    public static <T> APIResponse<T> success() {
        return new APIResponse<>(1, "成功", null);
    }

    public static <T> APIResponse<T> fail(String message) {
        return new APIResponse<>(0, message, null);
    }

    public static <T> APIResponse<T> fail(int code, String message) {
        return new APIResponse<>(code, message, null);
    }
}
