package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.FreezeAndThaw_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 券 冻结/解冻 接口返回Model
 */
@ApiModel("券 冻结/解冻 接口返回Model")
public class FreezeAndThawModel {

    @ApiModelProperty(value = "是否成功", required = false)
    private boolean IsSuccess;

    @ApiModelProperty(value = "每张券的操作结果", required = false)
    private List<FreezeAndThaw_Out> FreezeAndThawList;

    public boolean isSuccess() {
        return IsSuccess;
    }

    public void setSuccess(boolean isSuccess) {
        IsSuccess = isSuccess;
    }

    public List<FreezeAndThaw_Out> getFreezeAndThawList() {
        return FreezeAndThawList;
    }

    public void setFreezeAndThawList(List<FreezeAndThaw_Out> freezeAndThawList) {
        FreezeAndThawList = freezeAndThawList;
    }
}
