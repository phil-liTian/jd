package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

@Document(collection = "OneIdUserRelation")
public class OneIdUserRelation extends BaseEntity {

    /**
     *虚拟的mallId（第三方应用的参数）
     */
    private Long virtualMallId;

    /**
     *项目mallId
     */
    private Long projectMallId;

    /**
     *集团用戶Uid
     */
    private Long groupUserId;

    /**
     *open用户id
     */
    private String openUserId;

    /**
     *项目UId
     */
    private Long projectUId;
    /**
     *项目名称
     */
    private String projectName;
    /**
     *手机号
     */
    private String mobile;
    /**
     *关联时间
     */
    private LocalDateTime correlationTime;
    /**
     *状态
     * 0 已解绑
     * 1 绑定
     */
    private Integer status;
    /**
     *解绑时间
     */
    private LocalDateTime unbindTime;

    /**
     * 所属商场code
     */
    private String mallCode;

    public Long getVirtualMallId() {
        return virtualMallId;
    }

    public void setVirtualMallId(Long virtualMallId) {
        this.virtualMallId = virtualMallId;
    }

    public Long getProjectUId() {
        return projectUId;
    }

    public void setProjectUId(Long projectUId) {
        this.projectUId = projectUId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getCorrelationTime() {
        return correlationTime;
    }

    public void setCorrelationTime(LocalDateTime correlationTime) {
        this.correlationTime = correlationTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getUnbindTime() {
        return unbindTime;
    }

    public void setUnbindTime(LocalDateTime unbindTime) {
        this.unbindTime = unbindTime;
    }

    public Long getProjectMallId() {
        return projectMallId;
    }

    public void setProjectMallId(Long projectMallId) {
        this.projectMallId = projectMallId;
    }

    public Long getGroupUserId() {
        return groupUserId;
    }

    public void setGroupUserId(Long groupUserId) {
        this.groupUserId = groupUserId;
    }

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
    }
}
