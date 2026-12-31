package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 是否超级管理员响应
 */
@Data
@Accessors(chain = true)
public class IsSuperModelAdminResponse {
    private Boolean isSuperAdmin;
}