package com.jd.paas.custom.mp.contract.response.dto.enterprise;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 项目下拉项
 */
@Data
public class EnterpriseMallOptionDTO {
    @ApiModelProperty(value = "项目ID")
    private Long id;

    @ApiModelProperty(value = "项目名称")
    private String name;
}
