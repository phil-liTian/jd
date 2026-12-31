package com.jd.mallcoo.custom.pojo.mongo.custom.jibao;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Field;

public class JBTaskCompletion extends BaseMallIdEntity {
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
}
