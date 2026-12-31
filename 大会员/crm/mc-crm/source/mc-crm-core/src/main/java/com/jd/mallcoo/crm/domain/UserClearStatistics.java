package com.jd.mallcoo.crm.domain;

import com.baomidou.mybatisplus.annotation.TableField;

import java.math.BigDecimal;
import java.time.LocalDateTime;


public class UserClearStatistics {
    /**
     * 清零时间
     */
    @TableField("expire_time")
    private LocalDateTime expireTime;

    /**
     * 清零积分
     */
    @TableField("clear_bonus")
    private BigDecimal clearBonus;

    /**
     * 项目id
     */
    @TableField("project_id")
    private Long projectId;

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public BigDecimal getClearBonus() {
        return clearBonus;
    }

    public void setClearBonus(BigDecimal clearBonus) {
        this.clearBonus = clearBonus;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
