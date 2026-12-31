package com.jd.mallcoo.custom.mp.contract.request.ifc;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-05-27
 */
public class StafferPageRequest extends BasePageRequest {

    /**
     * 关键字查询
     */
    @JsonProperty("Keywords")
    private String keywords;

    /**
     * 状态
     */
    @JsonProperty("DutyStatus")
    private Integer dutyStatus;

    public String getKeywords() {
        return keywords;
    }

    public void setKeywords(String keywords) {
        this.keywords = keywords;
    }

    public Integer getDutyStatus() {
        return dutyStatus;
    }

    public void setDutyStatus(Integer dutyStatus) {
        this.dutyStatus = dutyStatus;
    }
}
