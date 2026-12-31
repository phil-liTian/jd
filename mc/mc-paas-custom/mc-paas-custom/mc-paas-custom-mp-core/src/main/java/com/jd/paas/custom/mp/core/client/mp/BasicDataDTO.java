package com.jd.paas.custom.mp.core.client.mp;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Desc 基础数据
 */
@Data
public class BasicDataDTO {
    @ApiModelProperty("主键")
    private Long id;
    @ApiModelProperty("编码")
    private String code;
    @ApiModelProperty("名称")
    private String name;
    @ApiModelProperty("图标")
    private String icon;
    @ApiModelProperty("父级ID")
    private Long parentId;
    @ApiModelProperty("排序")
    private Integer sortNum;
    @ApiModelProperty("描述")
    private String desc;
}
