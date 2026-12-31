package com.jd.mallcoo.open.api.web.client.consume.response;

import lombok.Data;

import java.util.Date;

/**
 * 消费结果模型
 */
@Data
public class ConsumeResultModel {
    private Double bonus;
    private Double curBonus;
    private String tradeID;
    private Date createTime;
}