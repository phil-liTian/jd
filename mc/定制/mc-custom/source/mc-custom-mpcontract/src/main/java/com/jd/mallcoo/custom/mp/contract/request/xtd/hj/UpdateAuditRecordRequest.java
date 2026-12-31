package com.jd.mallcoo.custom.mp.contract.request.xtd.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * @author liuxiaoqing45
 * @date 2026-04-01
 */
public class UpdateAuditRecordRequest extends BaseIdRequest {


    /**
     * 审核状态
     * -1：审核不通过
     * 1：审核通过
     */
    @JsonProperty("AuditStatus")
    private  int auditStatus;


    /**
     * 备注
     */
    @JsonProperty("Remark")
    private  String remark;

    public int getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(int auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
