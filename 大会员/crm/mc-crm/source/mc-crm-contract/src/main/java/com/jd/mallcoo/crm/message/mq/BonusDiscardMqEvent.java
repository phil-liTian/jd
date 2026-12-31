package com.jd.mallcoo.crm.message.mq;

/**
 * 积分作废 MQ 事件
 *
 * @author yuanchengman
 * @date 2021-03-15
 */
public class BonusDiscardMqEvent extends BaseMqMsg {
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 用户外部编号
     */
    private String userRefId;
    /**
     * 积分申请单号
     */
    private String refId;
    /**
     * 积分类型
     */
    private int bonusAction;
    /**
     * 作废原因
     */
    private String remark;
    /**
     * 会员Id
     */
    private Long memberId;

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

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public int getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(int bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }
}
