package com.jd.mallcoo.open.api.web.client.memberpro.request;

import lombok.Data;

/**
 * 获取商场付费会员配置请求
 */
@Data
public class GetConfigByMallIDRequest {
    /**
     * 商场ID
     */
    private Long mallID;
}