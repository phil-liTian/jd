package com.jd.mallcoo.open.api.web.client.groupon.request;

import lombok.Data;

/**
 * 增加用户额外购买机会请求
 */
@Data
public class AddUserBuyChanceRequest {
    private Long mallID;
    private Long activityId;
    private Long userId;
    private String businessOrderId;
    private String businessType;  // BuyChanceBusinessType enum as string
    private Integer count;
    private String businessCode;
}