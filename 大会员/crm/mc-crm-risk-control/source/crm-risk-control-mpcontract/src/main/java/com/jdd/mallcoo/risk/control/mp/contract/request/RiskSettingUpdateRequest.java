package com.jdd.mallcoo.risk.control.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * 更新风控基础设置请求参数类
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@ApiModel
public class RiskSettingUpdateRequest {
    @Min(value = 0, message = "风险基础设置id必须大于等于0")
    @ApiModelProperty(value = "风险基础设置id")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
