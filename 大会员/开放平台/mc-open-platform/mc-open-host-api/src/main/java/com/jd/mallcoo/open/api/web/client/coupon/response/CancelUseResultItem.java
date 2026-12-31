package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

/**
 * 核销撤销结果项
 */
@Data
public class CancelUseResultItem {
    private String openUserID;
    private String mallCardNo;
    private String mobile;
    private String vCode;
    private Boolean isSuccess;
    private Integer code;
    private String msg;
    private String traceID;
}