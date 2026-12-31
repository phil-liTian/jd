package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalTime;

/**
 * 降级预提醒规则
 *
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
public class MemberDeRemindRule {
    /**
     * 降级前多少天
     */
    private Long dayNum;
    /**
     * 降级时分秒，格式：HH:mm:ss
     */
    private LocalTime times;

    public Long getDayNum() {
        return dayNum;
    }

    public void setDayNum(Long dayNum) {
        this.dayNum = dayNum;
    }

    public LocalTime getTimes() {
        return times;
    }

    public void setTimes(LocalTime times) {
        this.times = times;
    }
}
