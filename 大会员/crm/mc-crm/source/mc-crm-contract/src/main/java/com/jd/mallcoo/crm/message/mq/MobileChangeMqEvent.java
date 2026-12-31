package com.jd.mallcoo.crm.message.mq;

/**
 * 手机号变更 MQ 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class MobileChangeMqEvent extends BaseMqMsg{
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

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

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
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
