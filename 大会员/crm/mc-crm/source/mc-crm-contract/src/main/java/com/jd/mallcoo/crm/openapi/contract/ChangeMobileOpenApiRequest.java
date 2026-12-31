package com.jd.mallcoo.crm.openapi.contract;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2021-08-03
 */
public class ChangeMobileOpenApiRequest {
    @JsonProperty("Mobile")
    private String newMobile;

    @JsonProperty("OldMobile")
    private String oldMobile;

    @JsonProperty("RefID")
    private Long userId;

    @JsonProperty("Remark")
    private String remark;

    @JsonProperty("UpdatorID")
    private Long updatorId;

    @JsonProperty("Updator")
    private String updator;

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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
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
