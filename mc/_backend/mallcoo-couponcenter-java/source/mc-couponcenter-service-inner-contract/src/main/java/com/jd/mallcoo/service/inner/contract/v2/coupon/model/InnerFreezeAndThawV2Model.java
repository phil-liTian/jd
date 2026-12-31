package com.jd.mallcoo.service.inner.contract.v2.coupon.model;

import com.jd.mallcoo.service.inner.contract.v2.coupon.entity.InnerFreezeAndThawV2_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 券 冻结/解冻 V2 内部返回给券中心Model
 */
@ApiModel("券 冻结/解冻 V2 内部返回给券中心Model")
public class InnerFreezeAndThawV2Model {

    @ApiModelProperty(value = "是否成功（注：若不用知道每张券的操作状态，则直接用此列判断操作结果即可）", required = false)
    private boolean IsSuccess;

    @ApiModelProperty(value = "每张券的操作结果", required = false)
    private List<InnerFreezeAndThawV2_Out> FreezeAndThawV2List;

    public boolean getIsSuccess() {
        return IsSuccess;
    }

    public void setIsSuccess(boolean IsSuccess) {
        this.IsSuccess = IsSuccess;
    }

    public List<InnerFreezeAndThawV2_Out> getFreezeAndThawV2List() {
        return FreezeAndThawV2List;
    }

    public void setFreezeAndThawV2List(List<InnerFreezeAndThawV2_Out> FreezeAndThawV2List) {
        this.FreezeAndThawV2List = FreezeAndThawV2List;
    }
}
