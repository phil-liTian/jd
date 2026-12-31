package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 用户手机是否存在响应
 */
@Data
@Accessors(chain = true)
public class UserMobileIsExistsResponse {
    private Boolean exists;
}