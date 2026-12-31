package com.jd.mallcoo.crm.usercenter.contract;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2021-08-30
 */
public class ChangeMobileUserCenterRequest {
    /**
     * 项目Id
     */
    @JsonProperty("MallID")
    private Long projectId;

    /**
     * 用户Id
     */
    @JsonProperty("RefID")
    private Long userId;

    /**
     * 新手机号
     */
    @JsonProperty("Mobile")
    private String newMobile;

    /**
     * 旧手机号
     */
    @JsonProperty("OldMobile")
    private String oldMobile;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;

    /**
     * 修改人Id
     */
    @JsonProperty("UpdatorID")
    private Long updatorId;

    /**
     * 修改人名称
     */
    @JsonProperty("Updator")
    private String updator;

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

    public String getNewMobile() {
        return newMobile;
    }

    public void setNewMobile(String newMobile) {
        this.newMobile = newMobile;
    }

    public String getOldMobile() {
        return oldMobile;
    }

    public void setOldMobile(String oldMobile) {
        this.oldMobile = oldMobile;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(Long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }
}
