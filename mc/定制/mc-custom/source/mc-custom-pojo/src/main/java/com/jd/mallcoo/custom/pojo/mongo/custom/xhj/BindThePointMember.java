package com.jd.mallcoo.custom.pojo.mongo.custom.xhj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-06-19
 */
@Document(collection ="XHJBindThePointMember")
public class BindThePointMember extends BaseStringEntity {
    /**
     * 用户ID
     */
    @Field("MallID")
    private long mallId;
    /**
     * 用户ID
     */
    @Field("UserId")
    private long userId;

    /**
     * 用户ID
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 绑定时间
     */
    @Field("BindTime")
    private LocalDateTime bindTime;
    /**
     * 是否绑定
     */
    @Field("IsBind")
    private boolean hasBind;
    /**
     * 解绑时间
     */
    @Field("UnBindTime")
    private LocalDateTime unBindTime;

    /**
     * 解绑来源
     */
    @Field("UnbindSource")
    private  Integer  unbindSource;
    /**
     * 兑换thePoint积分
     */
    @Field("ThePoint")
    private long thePoint;
    /**
     * 积分
     */
    @Field("Bonus")
    private long bonus;

    public long getThePoint() {
        return thePoint;
    }

    public void setThePoint(long thePoint) {
        this.thePoint = thePoint;
    }

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public Integer getUnbindSource() {
        return unbindSource;
    }

    public void setUnbindSource(Integer unbindSource) {
        this.unbindSource = unbindSource;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public LocalDateTime getBindTime() {
        return bindTime;
    }

    public void setBindTime(LocalDateTime bindTime) {
        this.bindTime = bindTime;
    }

    public boolean isHasBind() {
        return hasBind;
    }

    public void setHasBind(boolean hasBind) {
        this.hasBind = hasBind;
    }

    public LocalDateTime getUnBindTime() {
        return unBindTime;
    }

    public void setUnBindTime(LocalDateTime unBindTime) {
        this.unBindTime = unBindTime;
    }
}
