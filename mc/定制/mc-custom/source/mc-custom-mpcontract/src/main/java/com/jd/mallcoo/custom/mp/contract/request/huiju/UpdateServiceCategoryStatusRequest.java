package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-07-21
 */
public class UpdateServiceCategoryStatusRequest extends BaseMallIDRequest {

    @JsonProperty(value = "Id")
    private String id;

    /**
     * 状态
     * -1：删除
     */
    @JsonProperty(value = "Status")
    private int status;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
