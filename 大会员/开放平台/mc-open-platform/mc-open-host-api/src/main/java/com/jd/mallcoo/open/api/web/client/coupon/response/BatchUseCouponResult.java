package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.List;

/**
 * 批量核销券结果
 */
@Data
public class BatchUseCouponResult {
    private Long mcShopID;
    private String crmShopID;
    private String devShopID;
    private String posID;
    private String tradeSerialNo;
    private String orderNo;
    private String thirdOperator;
    private List<BatchUseCouponResultItem> useInfoList;
}