package com.jd.mallcoo.open.api.web.client.groupon.request;

import lombok.Data;

/**
 * 团购详情请求
 */
@Data
public class TuanDetailRequest {
    private Long mallId;
    private Long tuanId;
}