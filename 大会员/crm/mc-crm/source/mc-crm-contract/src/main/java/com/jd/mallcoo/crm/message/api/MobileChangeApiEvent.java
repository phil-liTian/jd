package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 手机号变更 API 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class MobileChangeApiEvent extends BaseApiMsg {
    /**
     * 用户id
     */
    @JsonProperty("RefID")
    private Long userId;

    /**
     * 旧手机号
     */
    @JsonProperty("OldMobile")
    private String oldMobile;

    /**
     * 新手机号
     */
    @JsonProperty("Mobile")
    private String newMobile;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getOldMobile() {
        return oldMobile;
    }

    public void setOldMobile(String oldMobile) {
        this.oldMobile = oldMobile;
    }

    public String getNewMobile() {
        return newMobile;
    }

    public void setNewMobile(String newMobile) {
        this.newMobile = newMobile;
    }
}
