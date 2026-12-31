package com.jd.mallcoo.cardvoucher.client.uniquecode.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据ID获取10位数字码请求
 */
@Data
@Accessors(chain = true)
public class GetNum10ByIDRequest {
    private String uCodeType;
    private Long id;
}