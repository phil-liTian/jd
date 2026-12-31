package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 用户手机是否存在请求
 */
@Data
@Accessors(chain = true)
public class UserMobileIsExistsRequest {
    private String mobile;
}