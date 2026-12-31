package com.jd.mallcoo.crm.contract.request;

import javax.validation.constraints.NotNull;
import java.math.BigDecimal;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-12
 */
public class AuditBonusRequest {
    @NotNull
    private Long bonusHistoryUserId;
    @NotNull
    private Integer auditStatus;
    private String remark;
    private Boolean isHandle;
    private BigDecimal bonus;
    private Long operatorId;
    private String operatorName;

    public Long getBonusHistoryUserId() {
        return bonusHistoryUserId;
    }

    public void setBonusHistoryUserId(Long bonusHistoryUserId) {
        this.bonusHistoryUserId = bonusHistoryUserId;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Boolean getHandle() {
        return isHandle;
    }

    public void setHandle(Boolean handle) {
        isHandle = handle;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }
}
