package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;
import java.util.Date;

/**
 * 积分审核MQ请求
 */
@Data
public class BonusVerifyMQRequest {
    private Long mallID;
    private Integer bonusAction;
    private String refID;
    private String desc;
    private Double bonus;
    private Integer bonusVerifyStatus;
    private Date bonusVerifyTime;
    private Double currentBonus;
    private Integer asyncStatus;
}