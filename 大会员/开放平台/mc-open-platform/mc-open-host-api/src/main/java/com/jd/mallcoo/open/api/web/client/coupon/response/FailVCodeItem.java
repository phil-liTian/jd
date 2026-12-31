package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

/**
 * 失败的券码项
 */
@Data
public class FailVCodeItem {
    private VCodeItem vCode;
    private String message;
}