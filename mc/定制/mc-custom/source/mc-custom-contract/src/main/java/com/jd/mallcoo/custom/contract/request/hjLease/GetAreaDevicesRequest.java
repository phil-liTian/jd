package com.jd.mallcoo.custom.contract.request.hjLease;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

public class GetAreaDevicesRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "物品类型")
    @NotNull(message = "物品类型不能为空")
    @Min(1)
    private Integer deviceType;

    public Integer getDeviceType() {
        return deviceType;
    }

}
