package com.jd.mallcoo.crm.message.model;

/**
 * 手机号变更事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class MobileChangeEvent extends BaseMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 旧手机号
     */
    private String oldMobile;

    /**
     * 新手机号
     */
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
