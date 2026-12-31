package com.jd.mallcoo.open.model.mongo.open.ext.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "MpOpenUser")
public class MpOpenUser {

    @Id
    @Field("_id")
    private String id;

    /**
     * 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
     */
    @Field("OpenUserID")
    private String openUserId;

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
     * 第三方系统类型ID
     *
     * @return
     */
    @Field("TPSTID")
    private String thirdPartySysTypeId;

    /**
     * 创建时间
     *
     * @return
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public MpOpenUser() {
    }

    public MpOpenUser(Long userId, Integer type, Long projectId, String thirdPartySysTypeId) {
        this.userId = userId;
        this.type = type;
        this.projectId = projectId;
        this.thirdPartySysTypeId = thirdPartySysTypeId;
        this.devId = 0L;
    }

    public MpOpenUser(Long userId, Integer type, Long projectId, Long devId) {
        this.userId = userId;
        this.type = type;
        this.projectId = projectId;
        this.thirdPartySysTypeId = null;
        this.devId = devId;
    }

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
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

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getThirdPartySysTypeId() {
        return thirdPartySysTypeId;
    }

    public void setThirdPartySysTypeId(String thirdPartySysTypeId) {
        this.thirdPartySysTypeId = thirdPartySysTypeId;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
