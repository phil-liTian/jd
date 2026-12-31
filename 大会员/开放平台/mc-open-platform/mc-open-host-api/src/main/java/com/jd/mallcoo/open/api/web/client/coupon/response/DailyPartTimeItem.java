package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

/**
 * 每日时间段项
 */
@Data
public class DailyPartTimeItem {
    private Integer week;
    private String startTime;
    private String endTime;
}