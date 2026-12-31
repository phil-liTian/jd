package com.jd.mallcoo.open.api.web.client.dev.request;

import lombok.Data;

/**
 * 获取应用列表请求
 */
@Data
public class GetAppListRequest {
    private Long devID;
    private Long mallID;
}