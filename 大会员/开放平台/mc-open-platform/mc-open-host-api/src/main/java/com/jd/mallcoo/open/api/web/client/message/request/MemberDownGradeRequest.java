package com.jd.mallcoo.open.api.web.client.message.request;

import lombok.Data;

import java.util.Date;

/**
 * 会员降级请求
 */
@Data
public class MemberDownGradeRequest {
    private Long mallId;
    private Long userId;
    private String currentGrade;
    private String targetGrade;
    private Date deadline;
}