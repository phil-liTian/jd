package com.jd.mallcoo.open.api.web.model.aigc;

import lombok.Data;

/**
 * 消息模型
 */
@Data
public class Message {

    /**
     * 内容
     */
    private String content;

    /**
     * 角色
     */
    private String role;

    /**
     * 工具调用
     */
    private Object toolCalls;
}
