package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.ZonedDateTime;
import java.util.Calendar;
import java.util.Date;

/**
 * @author liuxiaoqing45
 * @date 2022-08-30
 */
@Document(collection = "WeeklyIntegralRecord")
public class WeeklyIntegralRecord extends BaseIDEntity {
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 集团ID
     */
    @Field(value = "GroupId")
    private Long groupId;
    /**
     * 用户昵称
     */
    @Field(value = "NickName")
    private String nickName;
    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;

    /**
     * 周
     */
    @Field("WeekOfYear")
    private int weekOfYear;
    /**
     * 年
     */
    @Field("Year")
    private int year;
    /**
     * 积分
     */
    @Field("Integral")
    private long integral;
    /**
     * 第一次获取积分的时间
     */
    @Field("FirstGetIntegral")
    private LocalDateTime firstGetIntegral;

    /**
     * 第一次获取积分的时间
     */
    @Field("WeeklyFirstGetIntegral")
    private LocalDateTime weeklyFirstGetIntegral;


    public LocalDateTime getFirstGetIntegral() {
        return firstGetIntegral;
    }

    public void setFirstGetIntegral(LocalDateTime firstGetIntegral) {
        this.firstGetIntegral = firstGetIntegral;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public WeeklyIntegralRecord(
            long userId, Long groupId,
            String nickName, String avatar,
            long integral,LocalDateTime tradeTime,
            LocalDateTime firstGetIntegral) {
        this.userId = userId;
        this.groupId = groupId;
        this.nickName = nickName;
        this.avatar = avatar;
        this.integral=integral;
        this.firstGetIntegral=firstGetIntegral;
        this.weeklyFirstGetIntegral=LocalDateTime.now();
        //region 获取时间
        ZoneId zoneId = ZoneId.systemDefault();
        ZonedDateTime zonedDateTime =tradeTime.atZone(zoneId);
        Instant instant = zonedDateTime.toInstant();
        Date date = Date.from(instant);
        Calendar calendar = Calendar.getInstance();
        calendar.setFirstDayOfWeek(Calendar.MONDAY);
        calendar.setTime(date);
        this.year= calendar.get(Calendar.YEAR);
        this.weekOfYear= calendar.get(Calendar.WEEK_OF_YEAR);
        //endregion

    }
    public WeeklyIntegralRecord(){

    }
    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public int getWeekOfYear() {
        return weekOfYear;
    }

    public void setWeekOfYear(int weekOfYear) {
        this.weekOfYear = weekOfYear;
    }

    public int getYear() {
        return year;
    }

    public void setYear(int year) {
        this.year = year;
    }

    public LocalDateTime getWeeklyFirstGetIntegral() {
        return weeklyFirstGetIntegral;
    }

    public void setWeeklyFirstGetIntegral(LocalDateTime weeklyFirstGetIntegral) {
        this.weeklyFirstGetIntegral = weeklyFirstGetIntegral;
    }
}
