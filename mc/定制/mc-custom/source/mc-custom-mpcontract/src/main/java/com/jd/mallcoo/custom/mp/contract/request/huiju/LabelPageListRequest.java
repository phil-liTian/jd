package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-07-27
 */
public class LabelPageListRequest extends BasePageRequest {
    /**
     * 标签名称
     */
    @ApiModelProperty(value = "标签名称",name = "Name")
    @JsonProperty("Name")
    private String name;
    /**
     * 状态
     * 1:启用
     * 0:禁用
     */
    @ApiModelProperty(value = "状态(1:启用,0:禁用)",name = "Status")
    @JsonProperty("Status")
    private  Integer status;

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
