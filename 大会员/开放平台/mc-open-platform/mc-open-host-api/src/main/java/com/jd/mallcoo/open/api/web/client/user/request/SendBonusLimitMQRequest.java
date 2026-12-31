package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

@Data
public class SendBonusLimitMQRequest {
    private Long mallID;
    private String refID;
    private String shopCode;
    private Double value;
    private Double ruleValue;
    private Integer bonusAction;
    private Integer curBonusAction;
    private Integer bonusLimitSceneType;
    private Integer bonusLimitObjType;
    private Integer bonusLimitActionType;
    private Integer bonusLimitTimeType;
    private String desc;
}