package com.jd.mallcoo.crm.mp.domain;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
public class BonusWrapperPageQueryParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 积分池id
     */
    private Long bonusPoolId;
    /**
     * 起始剩余可用积分
     */
    private BigDecimal bonusStart;
    /**
     * 截止剩余可用积分
     */
    private BigDecimal bonusEnd;

    /**
     * 起始创建时间
     */
    private LocalDateTime createTimeStart;

    /**
     * 截止创建时间
     */
    private LocalDateTime createTimeEnd;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public BigDecimal getBonusStart() {
        return bonusStart;
    }

    public void setBonusStart(BigDecimal bonusStart) {
        this.bonusStart = bonusStart;
    }

    public BigDecimal getBonusEnd() {
        return bonusEnd;
    }

    public void setBonusEnd(BigDecimal bonusEnd) {
        this.bonusEnd = bonusEnd;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }
}
