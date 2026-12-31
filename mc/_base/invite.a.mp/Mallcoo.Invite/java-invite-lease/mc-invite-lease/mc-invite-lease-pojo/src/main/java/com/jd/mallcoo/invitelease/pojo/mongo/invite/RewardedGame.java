package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 奖励游戏
 * @author mallcoo
 */
public class RewardedGame {
    
    /**
     * 游戏编号
     */
    @Field("ID")
    private Long id;
    
    /**
     * 游戏名称
     */
    @Field("Name")
    private String name;
    
    /**
     * 奖励数量
     */
    @Field("Count")
    private Integer count;
    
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

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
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