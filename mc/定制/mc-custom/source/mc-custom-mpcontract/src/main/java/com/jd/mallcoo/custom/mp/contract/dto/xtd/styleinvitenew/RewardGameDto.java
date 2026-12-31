package com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

public class RewardGameDto {
    /**
     * id
     */
    @JsonProperty(value = "Id")
    private long id ;

    /**
     * 游戏类型
     */
    @JsonProperty(value = "TypeName")
    private String typeName ;
    /**
     * 类型id
     */
    @JsonProperty(value = "TypeId")
    private int typeId ;

    /**
     * 游戏名称
     */
    @JsonProperty(value = "Name")
    private String name ;

    /**
     * 有效期-开始
     */
    @JsonProperty(value = "EStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime eStartTime ;

    /**
     * 有效期-结束
     */
    @JsonProperty(value = "EEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime eEndTime ;

    /**
     * 机会数
     */
    @JsonProperty(value = "RewardCount")
    private int rewardCount ;
    /**
     * 游戏地址
     */
    @JsonProperty(value = "Url")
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
