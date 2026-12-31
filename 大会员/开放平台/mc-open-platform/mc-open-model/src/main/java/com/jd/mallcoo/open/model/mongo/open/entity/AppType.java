package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 开发者应用类型
 *
 * @author zhangzhiheng19
 */
@Document(collection = "AppType")
public class AppType {

    /**
     * 主键ID
     */
    @Id
    @Field("_id")
    @AutoIncKey(db = DBConsts.Open, sequenceTable = "_Sequence")
    private long id;

    /**
     * 开发者ID
     */
    @Field("DevID")
    private long devId;

    /**
     * 类型名称
     */
    @Field("Name")
    private String name;

    /**
     * 状态
     */
    @Field("State")
    private Integer state;

    /**
     * 记录创建者id
     */
    @Field("CreateID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("CreateName")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("UpdateID")
    private Long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("UpdateName")
    private String updator;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(Long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }

    public long getDevId() {
        return devId;
    }

    public void setDevId(long devId) {
        this.devId = devId;
    }
}
