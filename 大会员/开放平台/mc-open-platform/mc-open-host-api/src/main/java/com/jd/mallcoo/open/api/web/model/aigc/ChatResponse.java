package com.jd.mallcoo.open.api.web.model.aigc;

import lombok.Data;

/**
 * 会话响应
 */
@Data
public class ChatResponse<T> {

    /**
     * 1 为正常 其他错误
     */
    private Integer code;

    /**
     * 接口数据
     */
    private T data;

    /**
     * 接口描述信息
     */
    private String message;

    public ChatResponse() {
        this.code = 1;
    }
}
