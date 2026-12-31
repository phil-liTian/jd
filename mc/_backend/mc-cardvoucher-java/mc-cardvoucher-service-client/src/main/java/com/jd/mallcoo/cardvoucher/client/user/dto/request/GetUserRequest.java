package com.jd.mallcoo.cardvoucher.client.user.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取用户信息请求
 */
@Data
@Accessors(chain = true)
public class GetUserRequest {
    private Long mallId;
    private String mobile;
    private Long userId;
}