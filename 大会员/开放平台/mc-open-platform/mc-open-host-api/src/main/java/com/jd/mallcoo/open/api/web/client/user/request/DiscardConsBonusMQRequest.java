package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 作废消费积分MQ请求
 */
@Data
public class DiscardConsBonusMQRequest {
    private Long mallID;
    private Integer bonusAction;
    private String refID;
    private String desc;
    private String cardRefID;
}