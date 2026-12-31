package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

/**
 * 冻结/解冻项
 */
@Data
public class FreezeAndThawItem {
    private String name;
    private String vCode;
    private Integer useState;
    private Integer code;
    private String message;
}