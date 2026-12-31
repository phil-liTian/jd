package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

import java.util.Date;

@Data
public class ExpiredBonusModel {
    private Double bonus;
    private Date clearTime;
}