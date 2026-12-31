package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 获取投放ID列表请求
 */
@Data
public class GetPICMIDByAPPIDParam {
    private String appID;
    private Integer pageIndex;
    private Integer pageSize;
}