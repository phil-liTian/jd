package com.jd.mallcoo.custom.mp.contract.request.xtd.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2026-04-01
 */
public class HJAuditRecordPageRequest extends BasePageRequest {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 审核状态
     * -1：审核不通过
     * 0：待审核
     * 1：审核通过
     */
    @JsonProperty("AuditStatus")
    private Integer auditStatus;

    /**
     * 原会籍ID
     */
    @JsonProperty("OriginalHJMallId")
    private Long originalHJMallId;

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public Long getOriginalHJMallId() {
        return originalHJMallId;
    }

    public void setOriginalHJMallId(Long originalHJMallId) {
        this.originalHJMallId = originalHJMallId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
