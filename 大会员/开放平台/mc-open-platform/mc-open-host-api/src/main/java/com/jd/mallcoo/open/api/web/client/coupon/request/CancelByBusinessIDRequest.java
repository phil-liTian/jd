package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 券作废（领取撤销）请求
 */
@Data
public class CancelByBusinessIDRequest {
    private Long mallID;
    private String openUserID;
    private String mallCardNo;
    private String mobile;
    private String bussinessID;
    private Boolean isAllSuccess = true;
}