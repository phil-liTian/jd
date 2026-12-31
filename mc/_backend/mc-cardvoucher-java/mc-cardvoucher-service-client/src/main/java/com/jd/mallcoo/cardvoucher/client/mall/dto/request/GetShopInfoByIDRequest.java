package com.jd.mallcoo.cardvoucher.client.mall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据ID获取店铺信息请求
 */
@Data
@Accessors(chain = true)
public class GetShopInfoByIDRequest {
    private Long shopId;
    private Long mallId;
}