package com.jd.paas.custom.api.contract.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

@Data
@ApiModel(description = "学生认证响应")
public class StudentVerifyResultDTO {

    @ApiModelProperty(value = "认证结果", required = true)
    private boolean success;

    public StudentVerifyResultDTO(){}
    public StudentVerifyResultDTO(boolean success){
        this.success = success;
    }
}
