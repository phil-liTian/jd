package com.jd.mallcoo.custom.mp.contract.request.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 重新计算预清零绿能请求
 * 
 * @author JoyCode
 * @date 2025-12-03
 */
@ApiModel("重新计算预清零绿能请求")
public class ReCalculatePreClearEnergyRequest extends BaseMallIDRequest {

    @ApiModelProperty("清零年度")
    private Integer clearYear;

    @ApiModelProperty("消费统计截止日期")
    private String consumeEndDate;

    @ApiModelProperty("调整绿能")
    private boolean resetEnergy;

    public Integer getClearYear() {
        return clearYear;
    }

    public void setClearYear(Integer clearYear) {
        this.clearYear = clearYear;
    }

    public String getConsumeEndDate() {
        return consumeEndDate;
    }

    public void setConsumeEndDate(String consumeEndDate) {
        this.consumeEndDate = consumeEndDate;
    }

    public boolean isResetEnergy() {
        return resetEnergy;
    }

    public void setResetEnergy(boolean resetEnergy) {
        this.resetEnergy = resetEnergy;
    }
}