package com.jd.mallcoo.custom.mp.contract.response.energy;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;


public class ExportPreClearEnergyResponse extends BaseDto {

    @ApiModelProperty(value = "用户ID")
    @ExcelProperty("用户ID")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    private String mobile;

    @ApiModelProperty(value = "待清零积分")
    @ExcelProperty("待清零积分")
    private Long preClearEnergyValue;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getPreClearEnergyValue() {
        return preClearEnergyValue;
    }

    public void setPreClearEnergyValue(Long preClearEnergyValue) {
        this.preClearEnergyValue = preClearEnergyValue;
    }
}
