package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

/**
 * 每日时间段
 */
@Data
public class DailyPartTime {
    private String startTime;
    private String endTime;
}