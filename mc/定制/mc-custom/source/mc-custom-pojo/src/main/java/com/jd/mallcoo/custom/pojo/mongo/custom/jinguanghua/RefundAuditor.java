package com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 审核信息
 */
public  class  RefundAuditor{
    /**
     * 审核时间
     */
    @Field("AuditTime")
    private LocalDateTime auditTime;

    /**
     * 审核人ID
     */
    @Field("AuditorID")
    private long auditorID;

    /**
     * 审核人
     */
    @Field("Auditor")
    private String auditor;

    /**
     * 审核备注
     */
    @Field("Remark")
    private String remark;

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public long getAuditorID() {
        return auditorID;
    }

    public void setAuditorID(long auditorID) {
        this.auditorID = auditorID;
    }

    public String getAuditor() {
        return auditor;
    }

    public void setAuditor(String auditor) {
        this.auditor = auditor;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
