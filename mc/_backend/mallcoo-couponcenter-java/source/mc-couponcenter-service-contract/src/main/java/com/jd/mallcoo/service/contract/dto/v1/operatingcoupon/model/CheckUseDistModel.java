package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model;

import java.util.List;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.CheckUseDist_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 用户指定券的使用距离校验 接口回参
 */
@ApiModel("用户指定券的使用距离校验 接口回参")
public class CheckUseDistModel {

    @ApiModelProperty(value = "券使用距离检查结果集合", required = false)
    private List<CheckUseDist_Out> CheckUseDistList;

    @ApiModelProperty(value = "用户位置距离商场位置的真实距离（单位：千米）", required = false)
    private double RealDist;

    public List<CheckUseDist_Out> getCheckUseDistList() {
        return CheckUseDistList;
    }

    public void setCheckUseDistList(List<CheckUseDist_Out> CheckUseDistList) {
        this.CheckUseDistList = CheckUseDistList;
    }

    public double getRealDist() {
        return RealDist;
    }

    public void setRealDist(double RealDist) {
        this.RealDist = RealDist;
    }
}
