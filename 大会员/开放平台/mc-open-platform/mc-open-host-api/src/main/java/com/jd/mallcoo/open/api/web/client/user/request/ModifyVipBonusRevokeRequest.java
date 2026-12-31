package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

@Data
public class ModifyVipBonusRevokeRequest {
    private Long mallID;
    private Long userID;
    private Integer bonusAction;
    private Double bonus;
    private String refID;
    private String rollBackRefID;
    private String reason;
    private String appChannelID;
    private String appChannelName;
    private Integer businessSourceID;
    private String businessSourceData;
    private String other;
}