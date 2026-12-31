package com.jd.mallcoo.custom.mp.contract.request.xidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 熙地港结算单状态修改请求
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@ApiModel("熙地港结算单状态修改请求")
public class XDGSettlementStatusRequest extends BaseIdRequest {

    @ApiModelProperty(value = "结算单状态：1-推送 3-作废", required = true)
    @NotNull(message = "结算单状态不能为空")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    @Override
    public String validate() {

        if (status == null) {
            return "目标状态不能为空";
        }
        if (status < 1 || status > 3) {
            return "目标状态值无效，必须在1-3之间";
        }
        return null;
    }
}