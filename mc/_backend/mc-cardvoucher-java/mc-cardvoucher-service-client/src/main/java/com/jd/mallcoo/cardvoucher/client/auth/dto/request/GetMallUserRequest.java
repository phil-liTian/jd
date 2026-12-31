package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场用户请求
 */
@Data
@Accessors(chain = true)
public class GetMallUserRequest {
    private Long mallId;
    private String perName;
    private Integer siteId;
}