package com.jd.mallcoo.open.api.web.client.memberpro.request;

import lombok.Data;

/**
 * 获取用户付费会员信息请求
 */
@Data
public class GetInfoByUIDRequest {
    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 用户ID
     */
    private Long userID;
}