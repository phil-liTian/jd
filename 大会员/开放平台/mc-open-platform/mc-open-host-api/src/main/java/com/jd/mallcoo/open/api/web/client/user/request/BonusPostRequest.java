package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

import java.util.Date;

@Data
public class BonusPostRequest {
    private Long mallID;
    private Long userID;
    private Integer bonusAction;
    private Double bonus;
    private Date bonusTime;
    private String refID;
    private String reason;
    private String appChannelID;
    private String appChannelName;
    private Integer businessSourceID;
    private String businessSourceData;
    private Long shopID;
    private String shopCode;
}