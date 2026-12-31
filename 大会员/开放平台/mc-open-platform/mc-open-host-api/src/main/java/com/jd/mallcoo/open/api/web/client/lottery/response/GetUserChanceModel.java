package com.jd.mallcoo.open.api.web.client.lottery.response;

import lombok.Data;

/**
 * 用户抽奖机会模型
 */
@Data
public class GetUserChanceModel {
    /** 剩余抽奖机会 */
    private Long count;
}