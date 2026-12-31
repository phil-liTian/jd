package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
public class UserBizStatusHistory {
    /**
     * 记录id
     */
    private Long id;
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 状态
     */
    private Integer busStatus;
    /**
     * 备注
     */
    private String remark;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 创建时间
     */
    private LocalDateTime createTime;
    /**
     * 操作人id
     */
    private Long createrId;

    /**
     * 操作人名称
     */
    private String creater;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getBusStatus() {
        return busStatus;
    }

    public void setBusStatus(Integer busStatus) {
        this.busStatus = busStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }
}
