package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;

/**
 * 获取商户信息请求
 */
@Data
public class GetShopInfoRequest {
    private Long mallID;
    private Long shopID;
    private String shopCode;
    /**
     * 是否忽略状态过滤
     */
    private Boolean isIgnoredStatus;
}
