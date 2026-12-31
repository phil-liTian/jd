package com.jd.mallcoo.cardvoucher.client.mall.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场信息响应
 */
@Data
@Accessors(chain = true)
public class GetMallInfoResponse {
    private Long mallId;
    private String mallName;
    private String mallCode;
    private String mallLogo;
    private String address;
    private String phone;
    private String status;
}