package com.jd.mallcoo.open.api.web.model.coupon.entity;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 每日可用时段
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class DailyPartTime {

    /**
     * 星期(存储：1 [代表周一]，2 [代表周二]...)
     */
    private Integer week;

    /**
     * 适用时段[开始] (格式: HH:mm:ss)
     */
    private String startTime;

    /**
     * 适用时段[结束] (格式: HH:mm:ss)
     */
    private String endTime;
}
