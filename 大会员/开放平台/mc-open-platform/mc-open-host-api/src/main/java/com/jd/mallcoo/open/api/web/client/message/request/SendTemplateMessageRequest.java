package com.jd.mallcoo.open.api.web.client.message.request;

import lombok.Data;

import java.util.Date;
import java.util.Map;

/**
 * 发送模板消息请求
 */
@Data
public class SendTemplateMessageRequest {
    private String module;
    private String event;
    private Long mallId;
    private Map<String, String> parameters;
    private Long userId;
    private Date sendTime;
}