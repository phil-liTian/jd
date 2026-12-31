package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

import java.util.List;

/**
 * 核销撤销请求
 */
@Data
public class CancelUseRequest {
    private Long mallID;
    private List<CancelUseItem> couponInfoList;
    private Integer changePlatform;
}