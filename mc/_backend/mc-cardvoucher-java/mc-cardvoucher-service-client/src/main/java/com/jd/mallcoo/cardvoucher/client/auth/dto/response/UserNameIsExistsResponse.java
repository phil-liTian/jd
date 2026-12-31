package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 用户名是否存在响应
 */
@Data
@Accessors(chain = true)
public class UserNameIsExistsResponse {
    private Boolean exists;
}