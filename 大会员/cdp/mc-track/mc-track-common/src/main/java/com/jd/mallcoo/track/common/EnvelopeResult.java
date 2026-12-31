package com.jd.mallcoo.track.common;

import lombok.Data;

/**
 * 统一响应结果封装类，用于封装接口返回数据。
 * <p>包含响应数据、状态码和消息信息。</p>
 */
@Data
public class EnvelopeResult<T> {

    /**
     * 响应数据
     */
    private T data;

    /**
     * 响应状态码
     */
    private int code;

    /**
     * 响应消息
     */
    private String message;

    /**
     * 判断请求是否成功
     *
     * @return true-成功，false-失败
     */
    public boolean isSuccess() {
        return 200 == code;
    }

    /**
     * 创建成功响应结果
     *
     * @return 成功响应结果对象
     */
    public static EnvelopeResult<String> ok() {
        var result = new EnvelopeResult<String>();
        result.code = 200;
        return result;
    }
}

