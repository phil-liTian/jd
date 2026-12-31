package com.jd.mallcoo.custom.mp.contract.request.gh.pet;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GHSavePetTagConfigRequest extends BaseMallIDRequest {

    @JsonProperty("TagId")
    @ApiModelProperty(value = "标签ID")
    private Long tagId;

    @JsonProperty("IsEnable")
    @ApiModelProperty(value = "是否启用：1-是 0-否")
    private Integer isEnable;

    public Long getTagId() { return tagId; }
    public void setTagId(Long tagId) { this.tagId = tagId; }
    public Integer getIsEnable() { return isEnable; }
    public void setIsEnable(Integer isEnable) { this.isEnable = isEnable; }
}
