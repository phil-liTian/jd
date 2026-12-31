package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class SelectCircleRequest extends BaseMallIDRequest {
    /**
     * 关键字
     */
    @JsonProperty(value = "Keyword")
    private String keyword;
    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @ApiModelProperty(value = "Type", name = "类型1：个人塘;2：商家塘;3：商家分塘")
    @JsonProperty(value = "Type")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }
}
