package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 批量查询券状态【第三方平台专用】 入参
 */
@ApiModel("批量查询券状态【第三方平台专用】 入参")
public class GetBatchUseStateByVCodeModel {

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "使用状态（单券状态）（UseCouponState枚举）", required = false)
    private int UseState;

    public GetBatchUseStateByVCodeModel() {
    }

    public GetBatchUseStateByVCodeModel(String VCode, int useState) {
        this.VCode = VCode;
        UseState = useState;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }
}
