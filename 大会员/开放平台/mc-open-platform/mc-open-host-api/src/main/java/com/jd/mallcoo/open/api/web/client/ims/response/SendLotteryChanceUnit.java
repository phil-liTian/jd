package com.jd.mallcoo.open.api.web.client.ims.response;

import lombok.Data;

import java.util.Date;

/**
 * 发送抽奖机会单元
 */
@Data
public class SendLotteryChanceUnit {
    private Long id;
    private String name;
    private String typeName;
    private Date displayTimeBegin;
    private Date displayTimeEnd;
    private Integer count;
}