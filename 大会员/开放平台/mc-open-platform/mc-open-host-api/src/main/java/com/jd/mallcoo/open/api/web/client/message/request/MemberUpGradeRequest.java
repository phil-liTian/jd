package com.jd.mallcoo.open.api.web.client.message.request;

import lombok.Data;

/**
 * 会员升级请求
 */
@Data
public class MemberUpGradeRequest {
    private Long mallId;
    private Long userId;
    private String currentGrade;
    private String targetGrade;
}