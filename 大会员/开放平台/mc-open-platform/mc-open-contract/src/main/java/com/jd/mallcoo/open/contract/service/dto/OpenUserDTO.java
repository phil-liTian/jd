package com.jd.mallcoo.open.contract.service.dto;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class OpenUserDTO {

    /**
     * 主建
     */
    private String id;

    /**
     * 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
     */
    private String openUserId;

    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 用户类型
     */
    private Integer type;

    /**
     * 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     */
    private Long projectId;

    /**
     * 开发者ID
     */
    private Long devId;

    /**
     * 第三方系统类型ID
     */
    private String thirdPartySysTypeId;

    /**
     * 创建时间
     */
    private LocalDateTime createTime;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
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
