package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

import java.util.Date;

@Data
public class UpdateCRMConsumeBonusRequest {
    private Long mallID;
    private String tradeNo;
    private String cardID;
    private Integer bonusAction;
    private Double amount;
    private Date tradeTime;
    private Long shopID;
    private String shopCode;
    private String consumeTradeNo;
    private String deviceNO;
    private Date returnTime;
    private Double returnAmount;
    private Double bonus;
    private String appChannelID;
    private String appChannelName;
    private Integer payType;
    private Integer businessSourceID;
    private String businessSourceData;
}