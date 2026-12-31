package com.jd.mallcoo.pojo.entity;

import java.time.LocalDateTime;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 指定可用日期段【年月日】
 */
public class PartDate {

    /**
     * 适用日期[开始]
     */
    @Field("DateBegin")
    private LocalDateTime dateBegin;

    /**
     * 适用日期[结束]
     */
    @Field("DateEnd")
    private LocalDateTime dateEnd;

    // Getters and setters

    public LocalDateTime getDateBegin() {
        return dateBegin;
    }

    public void setDateBegin(LocalDateTime dateBegin) {
        this.dateBegin = dateBegin;
    }

    public LocalDateTime getDateEnd() {
        return dateEnd;
    }

    public void setDateEnd(LocalDateTime dateEnd) {
        this.dateEnd = dateEnd;
    }
}
