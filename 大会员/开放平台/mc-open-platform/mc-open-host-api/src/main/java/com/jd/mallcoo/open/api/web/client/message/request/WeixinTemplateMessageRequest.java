package com.jd.mallcoo.open.api.web.client.message.request;

import lombok.Data;

import java.util.Map;

/**
 * 微信模板消息请求
 */
@Data
public class WeixinTemplateMessageRequest {
    private Long mallId;
    private Long userId;
    private String templateId;
    private String data;
    private String url;
    private String appId;
    private String pagePath;
}