package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.Date;

/**
 * 发券结果
 */
@Data
public class GetCouponResult {
    private String openUserID;
    private String traceID;
    private String bussinessID;
    private String picmid;
    private String vCode;
    private Boolean isSuccess;
    private Integer code;
    private String failReason;
    private Date enableTime;
    private Date overdueTime;
}