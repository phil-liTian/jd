package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 获取会员信息请求
 */
@Data
public class GetMemberInfoRequest {
    private Long mallID;
    private String parkCode;
    private String plateNo;
}