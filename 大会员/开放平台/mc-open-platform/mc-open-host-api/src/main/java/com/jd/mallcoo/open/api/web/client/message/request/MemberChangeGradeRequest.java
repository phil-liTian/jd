package com.jd.mallcoo.open.api.web.client.message.request;

import lombok.Data;

import java.util.Date;

/**
 * 会员等级变更请求
 */
@Data
public class MemberChangeGradeRequest {
    private Long mallId;
    private Long userId;
    private String currentGrade;
    private String originalGrade;
    private Date changeTime;
}