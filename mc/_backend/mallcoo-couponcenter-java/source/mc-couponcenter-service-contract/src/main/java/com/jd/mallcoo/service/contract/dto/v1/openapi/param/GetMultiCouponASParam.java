package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 发券接口入参，支持配置是否要求全部成功
 */
@ApiModel("发券接口入参，支持配置是否要求全部成功")
public class GetMultiCouponASParam extends GetMultiCouponParam {

    /**
     * 是否必须全部成功（如果此字段等于true，则有一张券发送失败则全部券都将发送失败）
     */
    @ApiModelProperty(value = "是否必须全部成功（如果此字段等于true，则有一张券发送失败则全部券都将发送失败）", required = false)
    private boolean IsAllSuccess;

    public boolean getIsAllSuccess() {
        return IsAllSuccess;
    }

    public void setIsAllSuccess(boolean allSuccess) {
        IsAllSuccess = allSuccess;
    }
}
