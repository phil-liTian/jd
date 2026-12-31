package com.jd.mallcoo.open.api.web.client.paycenter.response;

import lombok.Data;

import java.util.Date;

/**
 * 退款响应
 */
@Data
public class RefundResponse {
    /** 退款单号 */
    private String refundId;
    /** 创建时间 */
    private Date createTime;
}