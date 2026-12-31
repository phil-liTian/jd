package com.jd.paas.custom.api.contract.response.formatcontent;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * 业态列表项DTO
 */
@Data
@ApiModel("业态列表项")
public class FormatContentListDTO {

    /**
     * 业态ID
     */
    @ApiModelProperty(value = "业态ID", required = true)
    private Long id;

    /**
     * 主标题
     */
    @ApiModelProperty(value = "主标题", required = true)
    private String mainTitle;
}
