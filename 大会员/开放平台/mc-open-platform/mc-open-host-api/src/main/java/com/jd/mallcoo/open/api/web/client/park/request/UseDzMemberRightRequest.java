package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 核销大悦城会员权益请求
 */
@Data
public class UseDzMemberRightRequest {
    private Long mallID;
    private String parkCode;
    private String cardNo;
    private String mobile;
    private String rightID;
}