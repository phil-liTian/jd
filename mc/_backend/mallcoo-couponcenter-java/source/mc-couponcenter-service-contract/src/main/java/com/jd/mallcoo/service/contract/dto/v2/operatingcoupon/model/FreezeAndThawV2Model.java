package com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.model;

import java.util.List;

import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.entity.FreezeAndThawV2_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券 冻结/解冻 V2 返回Model
 */
@ApiModel("券 冻结/解冻 V2 返回Model")
public class FreezeAndThawV2Model {

    /**
     * 是否成功（注：若不用知道每张券的操作状态，则直接用此列判断操作结果即可）
     */
    @ApiModelProperty(value = "是否成功（注：若不用知道每张券的操作状态，则直接用此列判断操作结果即可）", required = false)
    private boolean IsSuccess;

    /**
     * 每张券的操作结果
     */
    @ApiModelProperty(value = "每张券的操作结果", required = false)
    private List<FreezeAndThawV2_Out> FreezeAndThawV2List;

    public boolean getIsSuccess() {
        return IsSuccess;
    }

    public void setIsSuccess(boolean isSuccess) {
        IsSuccess = isSuccess;
    }

    public List<FreezeAndThawV2_Out> getFreezeAndThawV2List() {
        return FreezeAndThawV2List;
    }

    public void setFreezeAndThawV2List(List<FreezeAndThawV2_Out> freezeAndThawV2List) {
        FreezeAndThawV2List = freezeAndThawV2List;
    }
}
