package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

import java.util.Date;

@Data
public class BonusHistoryItem {
    private Long bonusHistoryID;
    private Integer bonusType;
    private Double bonus;
    private Date bonusTime;
    private String desc;
}