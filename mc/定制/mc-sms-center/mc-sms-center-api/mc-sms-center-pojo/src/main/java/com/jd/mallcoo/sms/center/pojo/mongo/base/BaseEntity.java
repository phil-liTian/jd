package com.jd.mallcoo.sms.center.pojo.mongo.base;

import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.fasterxml.jackson.datatype.jsr310.deser.LocalDateTimeDeserializer;
import com.fasterxml.jackson.datatype.jsr310.ser.LocalDateTimeSerializer;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;
import com.jd.mallcoo.sms.center.common.enums.BizStatusEnum;

import java.time.LocalDateTime;

/**
 * @author mallcoo
 */
public class BaseEntity {

    public BaseEntity() {
        bizStatus = BizStatusEnum.NORMAL.getCode();
        createTime = LocalDateTime.now();
        updateTime = LocalDateTime.now();
    }

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private long id;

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
     * 数据状态
     */
    @Field(DBConst.BIZ_STATUS)
    private int bizStatus;

    /**
     * 数据迁移备注
     */
    @Field("SysModRemark")
    private String sysModRemark;

    public long getId() {
        return id;
    }

    public void setId(long id) {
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

    public int getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(int bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getSysModRemark() {
        return sysModRemark;
    }

    public void setSysModRemark(String sysModRemark) {
        this.sysModRemark = sysModRemark;
    }
}
