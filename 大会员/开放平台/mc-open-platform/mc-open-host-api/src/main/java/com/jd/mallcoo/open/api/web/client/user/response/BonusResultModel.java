package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

import java.util.Date;

@Data
public class BonusResultModel {
    private Double bonus;
    private Double curBonus;
    private String tradeID;
    private Date createTime;
}