package com.jd.mallcoo.crm.message.mq;

/**
 * 用户状态变更 MQ 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UserStateChangeMqEvent extends BaseMqMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 用户状态
     */
    private Integer bizStatus;

    /**
     * 备注
     */
    private String remark;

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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
