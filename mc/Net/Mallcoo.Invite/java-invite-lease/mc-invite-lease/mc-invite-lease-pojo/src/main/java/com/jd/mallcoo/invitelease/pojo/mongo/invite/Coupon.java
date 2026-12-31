package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 券
 * @author mallcoo
 */
public class Coupon {
    
    /**
     * 券ID
     */
    @Field("ID")
    private Long id;
    
    /**
     * 券码
     */
    @Field("VCode")
    private String vCode;
    
    /**
     * 启用时间
     */
    @Field("EnableTime")
    private LocalDateTime enableTime;
    
    /**
     * 过期时间
     */
    @Field("ExpiredTime")
    private LocalDateTime expiredTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public LocalDateTime getEnableTime() {
        return enableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.enableTime = enableTime;
    }

    public LocalDateTime getExpiredTime() {
        return expiredTime;
    }

    public void setExpiredTime(LocalDateTime expiredTime) {
        this.expiredTime = expiredTime;
    }
}