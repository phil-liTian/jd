package com.jd.mallcoo.cardvoucher.client.mall.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取店铺信息响应
 */
@Data
@Accessors(chain = true)
public class GetShopInfoResponse {
    private Long shopId;
    private String shopName;
    private String shopCode;
    private Long mallId;
    private String address;
    private String phone;
    private String status;
}