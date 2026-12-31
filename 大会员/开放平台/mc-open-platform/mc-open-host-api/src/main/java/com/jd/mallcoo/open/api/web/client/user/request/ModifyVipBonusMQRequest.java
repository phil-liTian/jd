package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

import java.util.Date;

@Data
public class ModifyVipBonusMQRequest {
    private Long mallID;
    private String cardRefID;
    private Double getBonus;
    private Double afterBonus;
    private Integer bonusAction;
    private String refID;
    private Date createTime;
    private Integer businessSourceID;
    private String businessSourceData;
    private String desc;
    private String cardTypeID;
}