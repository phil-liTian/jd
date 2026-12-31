package com.jd.paas.custom.mp.core.client.mp;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Desc 基础数据列表查询入参
 */
@Data
public class BasicDataGetListByCodeRequest {
    @ApiModelProperty("编码")
    private String code;
}
