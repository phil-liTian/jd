package com.jd.mallcoo.mp.mp.contract.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.activity.RightsSetParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 权限集参数模型
 * 对应.NET: RightsSetParamModel
 */
@Data
@Schema(description = "权限集参数模型")
public class RightsSetParamModel {
    
    /**
     * 是否有权限编辑
     */
    @JsonProperty("IsHasEdit")
    @Schema(description = "是否有权限编辑")
    private Boolean isHasEdit;
    
    /**
     * 优惠配置列表
     */
    @JsonProperty("List")
    @Schema(description = "优惠配置列表")
    private List<RightsSetParam> list;
}
