package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 获取会员权益请求
 */
@Data
public class GetMemberRightRequest {
    private Long mallID;
    private String cardNo;
    private String mobile;
}