package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 券冻结/解冻请求
 */
@Data
public class FreezeAndThawRequest {
    private Long mallID;
    private String openUserID;
    private String mallCardNo;
    private String mobile;
    private String bussinessID;
    private Boolean isFreeze;
    private Boolean isAllSuccess;
}