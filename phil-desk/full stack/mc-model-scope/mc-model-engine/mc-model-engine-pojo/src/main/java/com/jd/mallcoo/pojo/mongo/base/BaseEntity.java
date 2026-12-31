package com.jd.mallcoo.pojo.mongo.base;

import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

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
    @Field("creator_id")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("create_time")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("updator_id")
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("updator")
    private String updator;

    /**
     * 记录更新时间
     */
    @Field("update_time")
    private LocalDateTime updateTime;

    /**
     * 数据状态
     */
    @Field("biz_status")
    private int bizStatus;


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

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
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

    public int getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(int bizStatus) {
        this.bizStatus = bizStatus;
    }
}
