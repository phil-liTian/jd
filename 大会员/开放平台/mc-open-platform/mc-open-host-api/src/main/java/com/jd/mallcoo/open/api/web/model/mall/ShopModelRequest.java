package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;

/**
 * 商户模型请求（更新商户字段）
 */
@Data
public class ShopModelRequest {
    private Long mallID;
    private Long shopID;
    private String name;
    private String shopCode;
    private Double area;
    private Long updatorID;
    private String updator;
}
