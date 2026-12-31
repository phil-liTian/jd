package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

import java.util.List;

/**
 * 批量核销券请求
 */
@Data
public class BatchUseCouponParam {
    private Long mallID;
    private Long shopID;
    private String operatorID;
    private String operatorName;
    private Boolean isAllSuccess;
    private String posID;
    private String tradeSerialNo;
    private String orderNo;
    private String thirdOperator;
    private Double orderAmount;
    private List<BatchUseCouponItem> useInfoList;
}