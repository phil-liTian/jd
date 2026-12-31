package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-24
 */
public class ServiceRegisterRecordParameterDto extends ServiceRegisterParameterDto{
    /**
     * 用户选择的值
     */
    @JsonProperty("FieldValue")
    @ApiModelProperty(value = "用户选择或者输入的值")
    private String fieldValue ;
    /**
     * 备注
     */
    @JsonProperty("Remarks")
    @ApiModelProperty(value = "选择其他后的备注")
    private String remarks;

    public String getFieldValue() {
        return fieldValue;
    }

    public void setFieldValue(String fieldValue) {
        this.fieldValue = fieldValue;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
