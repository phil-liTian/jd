package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-12-03
 */
public class CommunityLabelListRequest extends BasePageRequest {
    /**
     * 频道名称
     */
    @JsonProperty(value = "Name")
    private String name;

    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private Integer status;

    /**
     * 1，大标签
     * 2.小标签
     */
    @JsonProperty(value = "Type")
    private Integer type;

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

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
