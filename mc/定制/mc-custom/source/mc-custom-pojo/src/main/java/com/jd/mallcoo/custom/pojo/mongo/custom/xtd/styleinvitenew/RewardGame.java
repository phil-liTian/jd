package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

public class RewardGame {
    /**
     * id
     */
    @Field(value = "Id")
    private long id ;

    /**
     * 游戏类型
     */
    @Field(value = "TypeName")
    private String typeName ;
    /**
     * 类型id
     */
    @Field(value = "TypeId")
    private int typeId ;

    /**
     * 游戏名称
     */
    @Field(value = "Name")
    private String name ;

    /**
     * 有效期-开始
     */
    @Field(value = "EStartTime")
    private LocalDateTime eStartTime ;

    /**
     * 有效期-结束
     */
    @Field(value = "EEndTime")
    private LocalDateTime eEndTime ;

    /**
     * 机会数
     */
    @Field(value = "RewardCount")
    private int rewardCount ;
    /**
     * 游戏地址
     */
    @Field(value = "Url")
    private String url ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public int getTypeId() {
        return typeId;
    }

    public void setTypeId(int typeId) {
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

    public int getRewardCount() {
        return rewardCount;
    }

    public void setRewardCount(int rewardCount) {
        this.rewardCount = rewardCount;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
