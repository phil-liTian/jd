package com.jd.mallcoo.custom.mp.contract.response.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Autor： ygm
 * @date： 2022/1/21
 * @description：
 */
public class WYApplicationFormLogRes extends BaseDto {
    /**
     * 申请单编号
     */
    @ApiModelProperty(value = "申请单编号")
    private String formId;

    /**
     * 订单流程
     */
    @ApiModelProperty(value = "订单流程")
    private String process;

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public String getProcess() {
        return process;
    }

    public void setProcess(String process) {
        this.process = process;
    }
}
