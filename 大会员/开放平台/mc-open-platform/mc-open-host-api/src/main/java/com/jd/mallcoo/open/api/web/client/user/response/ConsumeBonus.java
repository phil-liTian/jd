package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;
import java.util.Date;

/**
 * 消费积分信息
 */
@Data
public class ConsumeBonus {
    private String cardNo;
    private String mobile;
    private Long shopID;
    private String shopCode;
    private Date tradeTime;
    private Double bonus;
    private Double amount;
    private Double realAmount;
    private Double realBonus;
    private String tradeID;
}