package com.jd.mallcoo.open.api.web.client.mall.request;

import lombok.Data;

/**
 * 更新商场业态请求
 */
@Data
public class UpdateMallCateRequest {
    private Long id;
    private Long mallID;
    private String name;
    private String icon;
    private Integer order;
    private Integer categoryType;
}
