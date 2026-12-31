package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;

@ApiModel(value="检查新手机号是否已使用请求")
public class ChangeUserMobileCheckRequest {
    @ApiModelProperty(value = "新手机号")
    @NotBlank
    public String mobile;

    @ApiModelProperty(value = "集团Id")
    @Min(1)
    public long groupId;

    @ApiModelProperty(value = "项目Id")
    public long projectId;
}
