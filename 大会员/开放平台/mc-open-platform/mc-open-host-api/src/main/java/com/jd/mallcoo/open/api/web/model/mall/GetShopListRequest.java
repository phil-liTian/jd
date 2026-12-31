package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;

/**
 * 获取商户列表请求
 */
@Data
public class GetShopListRequest {
    private Long mallID;
    private String keyword;
    private Integer count;
    private Integer floorID;
}
