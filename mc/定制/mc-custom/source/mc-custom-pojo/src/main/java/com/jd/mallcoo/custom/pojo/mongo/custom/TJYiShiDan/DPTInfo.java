package com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalTime;

public class DPTInfo {

    @Field("TimeBegin")
    private LocalTime timeBegin;

    @Field("TimeEnd")
    private LocalTime timeEnd;

    public LocalTime getTimeBegin() {
        return timeBegin;
    }

    public void setTimeBegin(LocalTime timeBegin) {
        this.timeBegin = timeBegin;
    }

    public LocalTime getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(LocalTime timeEnd) {
        this.timeEnd = timeEnd;
    }
}
