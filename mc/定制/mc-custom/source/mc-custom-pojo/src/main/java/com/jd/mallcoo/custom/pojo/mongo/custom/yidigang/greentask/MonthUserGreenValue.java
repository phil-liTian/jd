package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "MonthUserGreenValue")
@AutoRepository
public class MonthUserGreenValue extends BusinessLongEntity {
    @Field("Month")
    private String month;
    @Field("Userid")
    private Long userid;
    @Field("MonthCumulativelyValue")
    private Long monthCumulativelyValue;
    @Field("UserName")
    private String userName;
    @Field("Avatar")
    private String avatar;

    public Long getMonthCumulativelyValue() {
        return monthCumulativelyValue;
    }

    public void setMonthCumulativelyValue(Long monthCumulativelyValue) {
        this.monthCumulativelyValue = monthCumulativelyValue;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getMonth() {
        return month;
    }

    public void setMonth(String month) {
        this.month = month;
    }

    public Long getUserid() {
        return userid;
    }

    public void setUserid(Long userid) {
        this.userid = userid;
    }

}
