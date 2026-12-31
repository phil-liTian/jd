package com.jd.mallcoo.custom.mp.contract.request.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 绿能预清零请求
 * 
 * @author JoyCode
 * @date 2024-11-27
 */
@ApiModel("绿能预清零请求")
public class ExportPreClearEnergyRequest extends BasePageRequest {

    @ApiModelProperty("清零年度")
    private Integer clearYear;

    public Integer getClearYear() {
        return clearYear;
    }

    public void setClearYear(Integer clearYear) {
        this.clearYear = clearYear;
    }
}