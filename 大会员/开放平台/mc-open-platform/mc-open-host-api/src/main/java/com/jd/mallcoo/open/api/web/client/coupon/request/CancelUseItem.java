package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 核销撤销项
 */
@Data
public class CancelUseItem {
    private String openUserID;
    private String mallCardNo;
    private String mobile;
    private String vCode;
    private String traceID;
}