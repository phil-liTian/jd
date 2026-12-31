package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;

/**
 * 获取商户分页列表请求
 */
@Data
public class GetShopPageListRequest {
    private Long mallID;
    private String keyword;
    private Integer floorID;
    private Integer blockID;
    private Integer pageIndex;
    private Integer pageSize;
    private Integer commercialTypeID;
}
