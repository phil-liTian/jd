package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

import java.util.List;

@Data
public class UpdateCRMConsumeBonusV2Request {
    private Long mallID;
    private String tradeNo;
    private String cardID;
    private Integer bonusAction;
    private Double payAmount;
    private String tradeTime;
    private Long shopID;
    private String shopCode;
    private String consumeTradeNo;
    private String deviceNO;
    private String returnTime;
    private Double returnAmount;
    private Double bonus;
    private String appChannelID;
    private String appChannelName;
    private Double totalAmount;
    private Double promotionAmount;
    private List<?> consumePromotionList;
    private List<?> consumePayList;
    private Integer businessSourceID;
    private String businessSourceData;
    private Integer bonusChannel;
    private String mobile;
    private String remark;
}