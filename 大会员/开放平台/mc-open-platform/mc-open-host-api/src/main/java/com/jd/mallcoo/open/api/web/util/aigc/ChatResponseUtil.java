package com.jd.mallcoo.open.api.web.util.aigc;

import com.jd.mallcoo.open.api.web.model.aigc.ChatResponse;

/**
 * 聊天响应工具类
 */
public class ChatResponseUtil {

    /**
     * 成功返回结果
     *
     * @param data 数据
     * @param msg  消息
     * @param <T>  数据类型
     * @return 响应对象
     */
    public static <T> ChatResponse<T> success(T data, String msg) {
        ChatResponse<T> response = new ChatResponse<>();
        response.setCode(1);
        response.setData(data);
        response.setMessage(msg);
        return response;
    }

    /**
     * 成功返回结果
     *
     * @param data 数据
     * @param <T>  数据类型
     * @return 响应对象
     */
    public static <T> ChatResponse<T> success(T data) {
        return success(data, "");
    }

    /**
     * 失败返回结果
     *
     * @param code 错误码
     * @param msg  错误信息
     * @param data 数据
     * @param <T>  数据类型
     * @return 响应对象
     */
    public static <T> ChatResponse<T> error(int code, String msg, T data) {
        ChatResponse<T> response = new ChatResponse<>();
        response.setCode(code);
        response.setMessage(msg);
        response.setData(data);
        return response;
    }

    /**
     * 失败返回结果
     *
     * @param code 错误码
     * @param msg  错误信息
     * @param <T>  数据类型
     * @return 响应对象
     */
    public static <T> ChatResponse<T> error(int code, String msg) {
        return error(code, msg, null);
    }
}
