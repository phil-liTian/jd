package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 插入CMS用户响应
 */
@Data
@Accessors(chain = true)
public class CmsUserInsertResponse {
    private Boolean success;
    private Long userId;
    private String message;
}