package com.jd.mallcoo.open.api.web.client.lottery.request;

import lombok.Data;

/**
 * 查询用户抽奖机会请求
 */
@Data
public class GetUserChanceRequest {
    private Long mallID;
    private Long biID;
    private Long userID;
}