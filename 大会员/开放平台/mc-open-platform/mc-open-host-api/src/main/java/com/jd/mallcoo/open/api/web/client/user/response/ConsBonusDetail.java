package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;
import java.util.Date;

/**
 * 消费积分详情
 */
@Data
public class ConsBonusDetail {
    private String tradeNo;
    private String mobile;
    private Long shopID;
    private String shopCode;
    private String shopName;
    private String tradeSerialNo;
    private String deviceID;
    private Date tradeTime;
    private Double amount;
    private Double bonus;
    private Double realAmount;
    private String tradeID;
    private String cardNo;
    private Double realBonus;
}