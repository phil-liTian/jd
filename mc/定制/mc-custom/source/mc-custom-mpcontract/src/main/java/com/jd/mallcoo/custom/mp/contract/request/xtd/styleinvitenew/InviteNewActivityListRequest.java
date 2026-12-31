package com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

public class InviteNewActivityListRequest extends BasePageRequest {

    /**
     * 活动名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 状态
     * -1:删除
     * 0：冻结
     * 1:正常
     */
    @JsonProperty(value = "Status")
    private Integer status;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
