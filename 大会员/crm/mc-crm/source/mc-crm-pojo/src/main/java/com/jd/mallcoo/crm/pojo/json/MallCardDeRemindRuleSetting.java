package com.jd.mallcoo.crm.pojo.json;

import java.time.LocalTime;

public class MallCardDeRemindRuleSetting {
    /**
     * 天数
     */
    private long dayNum;
    /**
     * 时间部分
     */
    private LocalTime times;

    public long getDayNum() {
        return dayNum;
    }

    public void setDayNum(long dayNum) {
        this.dayNum = dayNum;
    }

    public LocalTime getTimes() {
        return times;
    }

    public void setTimes(LocalTime times) {
        this.times = times;
    }
}
