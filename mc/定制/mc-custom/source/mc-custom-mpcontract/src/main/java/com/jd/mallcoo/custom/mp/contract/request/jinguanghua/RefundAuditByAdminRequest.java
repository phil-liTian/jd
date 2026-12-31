package com.jd.mallcoo.custom.mp.contract.request.jinguanghua;

/**
 * @author penghaiqing3
 * @date 2022/10/12 11:57
 * @desc
 */
public class RefundAuditByAdminRequest extends RefundByAdminRequest{
    /**
     * 审核状态 1:通过 -1:驳回
     */
    private int auditStatus = 0;

    /**
     * 审核备注
     */
    private String remark;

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
