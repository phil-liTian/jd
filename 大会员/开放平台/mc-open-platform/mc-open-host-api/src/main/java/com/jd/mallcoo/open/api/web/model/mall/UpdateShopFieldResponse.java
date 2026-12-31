package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;

/**
 * 更新商户字段响应 (V2)
 */
@Data
public class UpdateShopFieldResponse {
    private Long shopID;
    private String shopCode;
}
