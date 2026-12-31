package com.jd.mallcoo.custom.contract.request.hjLease;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

public class GetLeaseDescriptionRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "物品类型")
    @NotNull(message = "物品类型不能为空")
    @Min(1)
    private Integer deviceType;

    public Integer getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(Integer deviceType) {
        this.deviceType = deviceType;
    }

    @ApiModelProperty(value = "查询类型:1-物品介绍; 2-租借服务须知; 3-使用说明; 4-费用说明; 5-租借结束说明;")
    @NotNull(message = "查询类型不能为空")
    @Min(1)
    @InList(value = {1,2,3,4,5})
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
