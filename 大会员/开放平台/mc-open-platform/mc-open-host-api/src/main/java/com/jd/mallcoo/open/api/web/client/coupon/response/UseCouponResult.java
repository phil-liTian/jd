package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.Date;

/**
 * 券核销结果
 */
@Data
public class UseCouponResult {
    private Integer verification;
    private Long mcShopID;
    private String crmShopID;
    private String devShopID;
    private Date operatorTime;
    private String posid;
    private String tradeSerialNo;
    private String orderNo;
    private String thirdOperator;
}