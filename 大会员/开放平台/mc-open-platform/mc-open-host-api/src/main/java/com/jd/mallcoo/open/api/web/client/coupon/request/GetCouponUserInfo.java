package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 发券用户信息
 */
@Data
public class GetCouponUserInfo {
    private String openUserID;
    private String mobile;
    private String cardNo;
    private String nickName;
    private String userName;
    private String traceID;
    private String bussinessID;
    private String picmid;
}