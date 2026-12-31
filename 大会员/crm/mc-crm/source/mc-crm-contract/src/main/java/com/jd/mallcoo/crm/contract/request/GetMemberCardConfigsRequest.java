package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author zzc
 */
@ApiModel(value = "获取卡样请求")
public class GetMemberCardConfigsRequest {
    @ApiModelProperty(value = "项目Id")
    @Min(1)
    public long projectId;
}
