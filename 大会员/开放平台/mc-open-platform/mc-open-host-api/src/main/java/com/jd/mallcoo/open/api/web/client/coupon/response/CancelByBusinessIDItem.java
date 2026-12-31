package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

/**
 * 券作废项
 */
@Data
public class CancelByBusinessIDItem {
    private String vCode;
    private Boolean isSuccess = false;
    private Integer code;
    private String msg;
}