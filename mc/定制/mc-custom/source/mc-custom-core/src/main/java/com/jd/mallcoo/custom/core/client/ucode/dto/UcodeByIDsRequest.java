package com.jd.mallcoo.custom.core.client.ucode.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 唯一码批量查询请求
 *
 * @author liuxiaoqing45
 */
public class UcodeByIDsRequest {

    /**
     * 唯一码类型
     */
    @JsonProperty("ucType")
    private Integer ucType;

    /**
     * ID 列表，逗号分隔
     */
    @JsonProperty("ids")
    private String ids;

    /**
     * 分类
     */
    @JsonProperty("Num10")
    private Integer category;

    public UcodeByIDsRequest() {
    }

    public UcodeByIDsRequest(Integer ucType, String ids, Integer category) {
        this.ucType = ucType;
        this.ids = ids;
        this.category = category;
    }

    public Integer getUcType() {
        return ucType;
    }

    public void setUcType(Integer ucType) {
        this.ucType = ucType;
    }

    public String getIds() {
        return ids;
    }

    public void setIds(String ids) {
        this.ids = ids;
    }

    public Integer getCategory() {
        return category;
    }

    public void setCategory(Integer category) {
        this.category = category;
    }
}