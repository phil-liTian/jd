package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场用户响应
 */
@Data
@Accessors(chain = true)
public class GetMallUserResponse {
    private Long userId;
    private String userName;
    private String nickName;
    private Long mallId;
    private String mallName;
}