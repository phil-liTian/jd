package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 核销会员权益请求
 */
@Data
public class UseMemberRightRequest {
    private Long mallID;
    private String cardNo;
    private String mobile;
    private String rightID;
}