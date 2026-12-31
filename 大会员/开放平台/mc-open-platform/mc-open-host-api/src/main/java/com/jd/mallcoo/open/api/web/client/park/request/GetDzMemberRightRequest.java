package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 获取大悦城会员权益请求
 */
@Data
public class GetDzMemberRightRequest {
    private Long mallID;
    private String parkCode;
    private String cardNo;
    private String mobile;
    private String plateNo;
}