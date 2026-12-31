package com.jd.mallcoo.sms.center.pojo.mongo.base;

import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.fasterxml.jackson.datatype.jsr310.deser.LocalDateTimeDeserializer;
import com.fasterxml.jackson.datatype.jsr310.ser.LocalDateTimeSerializer;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author lxq
 * @date 2023-05-22
 */
public class BaseStringEntity {
    public BaseStringEntity() {
        hasDel =false;
        createTime = LocalDateTime.now();
        updateTime = LocalDateTime.now();
    }

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 记录创建者id
     */
    @Field(DBConst.CREATOR_ID)
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field(DBConst.CREATOR)
    private String creator;

    /**
     * 记录创建时间
     */
    @Field(DBConst.CREATE_TIME)
    @JsonDeserialize(using = LocalDateTimeDeserializer.class)
    @JsonSerialize(using = LocalDateTimeSerializer.class)
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field(DBConst.UPDATER_ID)
    private long updaterId;

    /**
     * 记录更新者用户名
     */
    @Field(DBConst.UPDATER)
    private String updater;

    /**
     * 记录更新时间
     */
    @Field(DBConst.UPDATE_TIME)
    @JsonDeserialize(using = LocalDateTimeDeserializer.class)
    @JsonSerialize(using = LocalDateTimeSerializer.class)
    private LocalDateTime updateTime;

    /**
     * 是否删除
     */
    @Field("IsDel")
    private boolean hasDel;
    /**
     * 配置类型
     */
    @Field("ProjectType")
    private  String  projectType;

    public String getProjectType() {
        return projectType;
    }

    public void setProjectType(String projectType) {
        this.projectType = projectType;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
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

    public long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public boolean isHasDel() {
        return hasDel;
    }

    public void setHasDel(boolean hasDel) {
        this.hasDel = hasDel;
    }
}
