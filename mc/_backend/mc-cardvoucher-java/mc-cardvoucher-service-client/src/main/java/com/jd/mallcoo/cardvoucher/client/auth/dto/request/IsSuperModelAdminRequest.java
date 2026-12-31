package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 是否超级管理员请求
 */
@Data
@Accessors(chain = true)
public class IsSuperModelAdminRequest {
    private Long userId;
    private Long roleId;
}