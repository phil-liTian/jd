package com.jd.mallcoo.open.api.web.client.ims.response;

import lombok.Data;

import java.util.Date;

/**
 * 发送达标机会单元
 */
@Data
public class SendReachedChanceUnit {
    private Long ibrid;
    private String ibrName;
    private String calcuWayDesc;
    private String calcuRuleDesc;
    private Date enableBeginTime;
    private Date enableEndTime;
    private Date showBeginTime;
    private Date showEndTime;
    private Integer count;
}