package com.jd.mallcoo.cardvoucher.client.mall.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 更新系统功能资源响应
 */
@Data
@Accessors(chain = true)
public class UpdateSysfunctionResResponse {
    private Boolean success;
    private String message;
}