package com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * 内容配置分页列表请求
 */
public class XTDContentConfigListRequest extends BasePageRequest {
    /**
     * 一级分类名称（模糊查询，为空则不筛选）
     */
    @JsonProperty(value = "FirstName")
    private String firstName;
    /**
     * 状态（可选筛选）
     */
    @JsonProperty(value = "Status")
    private Integer status;

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
