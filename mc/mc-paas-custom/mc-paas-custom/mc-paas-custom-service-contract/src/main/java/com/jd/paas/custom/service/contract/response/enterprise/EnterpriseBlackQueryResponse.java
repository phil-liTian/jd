package com.jd.paas.custom.service.contract.response.enterprise;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/8/28
 * @Desc 企业黑名单查询响应
 */
@ApiModel("企业黑名单查询响应")
@Data
public class EnterpriseBlackQueryResponse {

    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    @ApiModelProperty(value = "统一社会信用代码")
    private String creditCode;

    @ApiModelProperty(value = "企业名称")
    private String enterpriseName;

    @ApiModelProperty(value = "是否黑名单 0:非黑名单 1:黑名单")
    private Integer blackFlag;

    @ApiModelProperty(value = "是否黑名单")
    private Boolean black;
}
