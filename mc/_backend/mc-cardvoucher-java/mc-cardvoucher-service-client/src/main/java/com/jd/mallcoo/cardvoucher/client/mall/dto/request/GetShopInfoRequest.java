package com.jd.mallcoo.cardvoucher.client.mall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取店铺信息请求
 */
@Data
@Accessors(chain = true)
public class GetShopInfoRequest {
    private Long mallId;
    private Long shopId;
    private String shopCode;
}