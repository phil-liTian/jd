package com.jd.mallcoo.open.api.web.client.ims.response;

import lombok.Data;

/**
 * 发送优惠券单元
 */
@Data
public class SendCouponUnit {
    private Long couponId;
    private String ruleNo;
    private String name;
    private Integer successCount;
    private Integer failureCount;
    private Integer totalCount;
    private String batchID;
}