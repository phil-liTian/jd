package com.jd.mallcoo.open.api.web.client.mall.request;

import lombok.Data;

/**
 * 新增商场业态请求
 */
@Data
public class InsertMallCateRequest {
    private Long mallID;
    private Long parentID;
    private String name;
    private String icon;
    private Integer order;
    private Integer categoryType;
}
