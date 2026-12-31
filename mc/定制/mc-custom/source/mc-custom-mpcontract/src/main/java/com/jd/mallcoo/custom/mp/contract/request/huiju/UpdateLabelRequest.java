package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-07-27
 */
public class UpdateLabelRequest extends BaseMallIDRequest {
    /**
     * 标签名称
     */
    @ApiModelProperty(value = "标签ID",name = "ID")
    @JsonProperty("Id")
    private long id;
    /**
     * 标签名称
     */
    @ApiModelProperty(value = "标签名称",name = "Name")
    @JsonProperty("Name")
    private String name;
    ///**
    // * 状态
    // * 1:启用
    // * 0:禁用
    // */
    //@ApiModelProperty(value = "状态(1:启用,0:禁用)",name = "Status")
    //@JsonProperty("Status")
    //private  Integer status;
    /**
     * 权重
     */
    @ApiModelProperty(value = "权重",name = "Rank")
    @JsonProperty("Rank")
    private  long rank;

    public String getName() {
        return name;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }
}
