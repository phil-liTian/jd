package com.jd.mallcoo.crm.mp.client.model.usercenter;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2022-01-20
 */
public class ChangeMobileV2Request {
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
