package com.jd.paas.custom.service.contract.response.enterprise;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业员工关系同步响应
 */
@ApiModel("企业员工关系同步响应")
@Data
public class EnterpriseEmployeeRelationSyncResponse {

    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    @ApiModelProperty(value = "统一社会信用代码")
    private String creditCode;

    @ApiModelProperty(value = "同步条目总数")
    private Integer totalCount;

    @ApiModelProperty(value = "成功条目数")
    private Integer successCount;

    @ApiModelProperty(value = "失败条目数")
    private Integer failCount;

    @ApiModelProperty(value = "失败明细集合")
    private List<EnterpriseEmployeeRelationSyncFailDetail> failDetails;
}
