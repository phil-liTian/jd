package com.jd.mallcoo.custom.mp.contract.request.zhuoyue;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-04-07
 */
public class UpdateMemberExtRequest extends BaseIdRequest {
    /**
     * 备注
     */
    @JsonProperty("Remarks")
    private  String remarks;

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
