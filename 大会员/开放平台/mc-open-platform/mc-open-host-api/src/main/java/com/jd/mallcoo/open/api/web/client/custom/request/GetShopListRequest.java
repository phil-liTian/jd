package com.jd.mallcoo.open.api.web.client.custom.request;

import lombok.Data;

/**
 * 商户建议搜索请求
 */
@Data
public class GetShopListRequest {
    private Long mallID;
    private String keyword;
}