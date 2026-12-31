package com.jd.mallcoo.open.api.web.client.park.request;

import lombok.Data;

/**
 * 获取会员卡号请求
 */
@Data
public class GetMemberCardNoRequest {
    private Long mallID;
    private String parkCode;
    private String plateNo;
}