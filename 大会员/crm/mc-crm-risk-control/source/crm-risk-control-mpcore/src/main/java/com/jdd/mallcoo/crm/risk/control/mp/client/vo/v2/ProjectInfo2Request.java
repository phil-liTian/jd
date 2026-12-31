package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2020-12-17
 */
public class ProjectInfo2Request {
    /**
     * 子集团id
     */
    @JsonProperty("SubGroupID")
    private Long subGroupId;
    /**
     * 状态，默认传1
     */
    @JsonProperty("Status")
    private Integer status;

    public ProjectInfo2Request() {
        this.status = 1;
    }

    public Long getSubGroupId() {
        return subGroupId;
    }

    public void setSubGroupId(Long subGroupId) {
        this.subGroupId = subGroupId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
