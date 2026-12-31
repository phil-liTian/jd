package com.jd.mallcoo.custom.contract.request.xhj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-06-24
 */
public class ExchangeRecordRequest extends BaseMallIDRequest {

    /**
     *
     */
    @JsonProperty("LastId")
    private long lastId;
    /**
     *
     */
    @JsonProperty("PageSize")
    private int pageSize;

    public long getLastId() {
        return lastId;
    }

    public void setLastId(long lastId) {
        this.lastId = lastId;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }
}
