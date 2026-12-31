package com.jd.mallcoo.crm.message.model;

/**
 * 积分兑换期限变更事件
 *
 * @author yuanchengman
 * @date 2022-12-12
 */
public class BonusExDeadLineChangeEvent extends BaseMsg {

    /**
     * 积分池Id
     */
    private Long bonusPoolId;

    /**
     * 消费兑换积分有效期
     */
    private Integer bonusExDeadline;

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Integer getBonusExDeadline() {
        return bonusExDeadline;
    }

    public void setBonusExDeadline(Integer bonusExDeadline) {
        this.bonusExDeadline = bonusExDeadline;
    }
}
