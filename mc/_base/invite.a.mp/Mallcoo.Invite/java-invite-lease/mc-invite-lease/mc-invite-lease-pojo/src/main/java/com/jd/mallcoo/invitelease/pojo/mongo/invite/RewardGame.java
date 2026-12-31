package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 奖励游戏
 * @author mallcoo
 */
public class RewardGame {
    
    /**
     * 游戏编号
     */
    @Field("ID")
    private Long id;
    
    /**
     * 游戏类型
     */
    @Field("TypeName")
    private String typeName;
    
    /**
     * 类型id
     */
    @Field("TypeId")
    private Integer typeId;
    
    /**
     * 游戏名称
     */
    @Field("Name")
    private String name;
    
    /**
     * 有效期-开始
     */
    @Field("EStartTime")
    private LocalDateTime eStartTime;
    
    /**
     * 有效期-结束
     */
    @Field("EEndTime")
    private LocalDateTime eEndTime;
    
    /**
     * 机会数
     */
    @Field("RewardCount")
    private Integer rewardCount;
    
    /**
     * 状态
     */
    @Field("Status")
    private Integer status;
    
    /**
     * 游戏地址
     */
    @Field("Url")
    private String url;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public Integer getTypeId() {
        return typeId;
    }

    public void setTypeId(Integer typeId) {
        this.typeId = typeId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public LocalDateTime geteStartTime() {
        return eStartTime;
    }

    public void seteStartTime(LocalDateTime eStartTime) {
        this.eStartTime = eStartTime;
    }

    public LocalDateTime geteEndTime() {
        return eEndTime;
    }

    public void seteEndTime(LocalDateTime eEndTime) {
        this.eEndTime = eEndTime;
    }

    public Integer getRewardCount() {
        return rewardCount;
    }

    public void setRewardCount(Integer rewardCount) {
        this.rewardCount = rewardCount;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}