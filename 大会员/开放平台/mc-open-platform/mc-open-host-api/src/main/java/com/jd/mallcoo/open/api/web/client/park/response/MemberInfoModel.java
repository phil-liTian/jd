package com.jd.mallcoo.open.api.web.client.park.response;

import lombok.Data;

/**
 * 会员信息模型
 */
@Data
public class MemberInfoModel {
    private String mobile;
    private String cardNo;
    private String cardLevel;
    private Double bonus;
}