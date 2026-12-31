package com.jd.mallcoo.custom.mp.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-02-19
 */
public class UpdatePreUpgradeBlackCardRecordStatusRequest extends BaseIdRequest {

    /**
     * 状态
     *
     */
    @JsonProperty("Status")
    private int status;

    /**
     * 备注
     */
    @JsonProperty("Remarks")
    private String remarks;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
