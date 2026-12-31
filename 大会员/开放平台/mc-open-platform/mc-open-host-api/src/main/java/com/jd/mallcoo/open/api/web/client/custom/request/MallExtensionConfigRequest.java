package com.jd.mallcoo.open.api.web.client.custom.request;

import lombok.Data;

/**
 * 获取商场扩展配置请求
 */
@Data
public class MallExtensionConfigRequest {
    private Long mallID;
    private String configKey;
}