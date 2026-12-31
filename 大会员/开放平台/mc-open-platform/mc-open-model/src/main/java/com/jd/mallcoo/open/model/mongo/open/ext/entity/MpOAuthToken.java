package com.jd.mallcoo.open.model.mongo.open.ext.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
@Document("MpOAuthToken")
public class MpOAuthToken {

    @Id
    @Field("_id")
    private String id;

    /**
     * 用户Token
     */
    @Field("UserToken")
    private String userToken;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userId;

    /**
     * 用户类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     */
    @Field("ProjectID")
    private Long projectId;

    /**
     * 开发者ID
     */
    @Field("DevID")
    private Long devId;

    /**
     * 创建时间
     *
     * @return
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 失效时间
     *
     * @return
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 状态
     *
     * @return
     */
    @Field("Status")
    private int status;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getUserToken() {
        return userToken;
    }

    public void setUserToken(String userToken) {
        this.userToken = userToken;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
