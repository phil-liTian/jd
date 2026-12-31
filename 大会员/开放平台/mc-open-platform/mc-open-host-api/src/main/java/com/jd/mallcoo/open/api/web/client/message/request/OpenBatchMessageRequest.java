package com.jd.mallcoo.open.api.web.client.message.request;

import lombok.Data;

import java.util.List;

/**
 * App批量推送消息请求
 */
@Data
public class OpenBatchMessageRequest {
    private Long mallId;
    private List<String> tels;
    private String title;
    private String content;
    private String redirect;
    private String channel;
}