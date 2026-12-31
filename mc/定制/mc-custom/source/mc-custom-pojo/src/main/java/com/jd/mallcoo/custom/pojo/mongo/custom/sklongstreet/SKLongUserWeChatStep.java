package com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;

@Document(collection = "SKLongUserWeChatStep")
public class SKLongUserWeChatStep extends BaseMallIdEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;

    /**
     * 日期(yyyy-MM-dd)
     */
    @Field("Date")
    private String date;

    /**
     * 步数
     */
    @Field("Steps")
    private Long steps;
    @Field("TimeDate")
    private LocalDate timeDate;

    public LocalDate getTimeDate() {
        return timeDate;
    }

    public void setTimeDate(LocalDate timeDate) {
        this.timeDate = timeDate;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getDate() {
        return date;
    }

    public void setDate(String date) {
        this.date = date;
    }

    public Long getSteps() {
        return steps;
    }

    public void setSteps(Long steps) {
        this.steps = steps;
    }
}
