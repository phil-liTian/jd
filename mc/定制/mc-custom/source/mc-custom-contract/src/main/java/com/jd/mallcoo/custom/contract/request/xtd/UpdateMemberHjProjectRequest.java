package com.jd.mallcoo.custom.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2026-04-01
 */
public class UpdateMemberHjProjectRequest extends BaseMallIDRequest {
    /**
     * 会籍MallId
     */
    @JsonProperty("HJMallId")
    private long hjMallId;

    public long getHjMallId() {
        return hjMallId;
    }

    public void setHjMallId(long hjMallId) {
        this.hjMallId = hjMallId;
    }
}
