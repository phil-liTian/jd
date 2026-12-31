package com.jd.mallcoo.tuan.pojo.mongo.base;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.mongodb.ReadPreference;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;

import java.time.LocalDateTime;

/**
 * @author mallcoo
 */
public class IncBaseEntity {

    public IncBaseEntity() {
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
    @Field("CreatorID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("Creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("UpdatorID")
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("Updator")
    private String updator;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 数据状态
     */
    @Field("BizStatus")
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

    public String getSysModRemark() {
        return sysModRemark;
    }

    public void setSysModRemark(String sysModRemark) {
        this.sysModRemark = sysModRemark;
    }
}
