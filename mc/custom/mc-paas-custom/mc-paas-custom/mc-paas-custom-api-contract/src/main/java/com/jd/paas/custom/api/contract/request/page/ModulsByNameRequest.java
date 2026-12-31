package com.jd.paas.custom.api.contract.request.page;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

@Data
public class ModulsByNameRequest extends BaseMallIdRequest {
    @ApiModelProperty(value = "模块名称")
    private String templateName;
    @ApiModelProperty(value = "模板编号")
    private String configNo;
}
