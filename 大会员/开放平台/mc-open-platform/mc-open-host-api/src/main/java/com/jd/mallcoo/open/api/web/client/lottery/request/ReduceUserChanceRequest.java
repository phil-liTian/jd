package com.jd.mallcoo.open.api.web.client.lottery.request;

import lombok.Data;

/**
 * 扣减用户抽奖机会请求
 */
@Data
public class ReduceUserChanceRequest {
    private Long mallID;
    private Long biID;
    private Integer count;
    private Long userID;
}