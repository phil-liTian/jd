package com.jd.mallcoo.open.model.mongo.open.ext.entity;


import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 临时票据表
 *
 * @author zhangzhiheng19
 */
@Document(collection = "OAuthTempTicket")
public class OAuthTempTicket {

    @Id
    @Field("_id")
    private String id;

    /**
     * 临时票券
     */
    @Field("Ticket")
    private String ticket;

    /**
     * 用户ID
     */
    @Field("UserID")
    private long userId;

    /**
     * 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     */
    @Field("ProjectID")
    private long projectId;

    /**
     * 用户类型
     */
    @Field("Type")
    private int type;

    /**
     * 开发者ID
     */
    @Field("DevID")
    private long devId;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public OAuthTempTicket() {

    }

    public OAuthTempTicket(long userId, long projectId, int type, long devId) {
        this.userId = userId;
        this.projectId = projectId;
        this.type = type;
        this.devId = devId;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getTicket() {
        return ticket;
    }

    public void setTicket(String ticket) {
        this.ticket = ticket;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public long getDevId() {
        return devId;
    }

    public void setDevId(long devId) {
        this.devId = devId;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
