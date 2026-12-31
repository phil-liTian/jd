package com.jd.mallcoo.open.api.web.client.lottery.request;

import lombok.Data;

/**
 * 增加用户抽奖机会请求
 */
@Data
public class AddUserChanceRequest {
    private Long mallID;
    private Long biID;
    private Integer count;
    /** 机会类型: 8-接口调用赠送(LargessByAPI) */
    private Integer chanceType;
    private Long userID;
}