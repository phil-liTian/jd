package com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.param;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.FreezeAndThawParam;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券 冻结/解冻 V2 接口入参
 */
@ApiModel("券 冻结/解冻 V2 接口入参")
public class FreezeAndThawV2Param extends FreezeAndThawParam {
    @ApiModelProperty(value = "是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】", required = false)
    private boolean IsAllSuccess;

    public boolean getIsAllSuccess() {
        return IsAllSuccess;
    }

    public void setIsAllSuccess(boolean IsAllSuccess) {
        this.IsAllSuccess = IsAllSuccess;
    }
}
