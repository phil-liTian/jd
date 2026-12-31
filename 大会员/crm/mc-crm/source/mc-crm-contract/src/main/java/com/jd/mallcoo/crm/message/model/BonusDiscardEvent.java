package com.jd.mallcoo.crm.message.model;

/**
 * 积分作废事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class BonusDiscardEvent extends BaseMsg {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 积分申请单号
     */
    private String refId;

    /**
     * 积分类型
     */
    private Integer bonusAction;

    /**
     * 作废原因
     */
    private String remark;

    /**
     * 会员Id
     */
    private Long memeberId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getMemeberId() {
        return memeberId;
    }

    public void setMemeberId(Long memeberId) {
        this.memeberId = memeberId;
    }
}
