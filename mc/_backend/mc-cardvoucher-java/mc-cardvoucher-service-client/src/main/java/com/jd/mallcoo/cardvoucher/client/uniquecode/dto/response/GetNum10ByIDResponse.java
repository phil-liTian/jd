package com.jd.mallcoo.cardvoucher.client.uniquecode.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据ID获取10位数字码响应
 */
@Data
@Accessors(chain = true)
public class GetNum10ByIDResponse {
    private String code;
}