package com.jd.mallcoo.custom.host.mp.web.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取小程序列表请求参数
 * 
 * @author qianbingshun
 * @date 2026-01-08
 */
public class GetWxMiniAppListRequest extends BaseMallIDRequest {
    
    /**
     * 是否发布
     */
    @ApiModelProperty(value = "是否发布", example = "false")
    @JsonProperty("IsPublish")
    private Boolean isPublish;

    public Boolean getIsPublish() {
        return isPublish;
    }

    public void setIsPublish(Boolean isPublish) {
        this.isPublish = isPublish;
    }
}