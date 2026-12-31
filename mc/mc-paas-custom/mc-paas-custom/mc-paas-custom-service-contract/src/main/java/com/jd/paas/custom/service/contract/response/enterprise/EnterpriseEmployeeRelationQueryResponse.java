package com.jd.paas.custom.service.contract.response.enterprise;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author Liu-Peng
 * @Date 2026/9/1
 * @Desc 企业员工关系查询响应（集团下所有企业的员工关系列表）
 */
@ApiModel("企业员工关系查询响应")
@Data
public class EnterpriseEmployeeRelationQueryResponse {

    @ApiModelProperty(value = "查询使用的员工手机号（UserID 链路为反查所得）")
    private String mobile;

    @ApiModelProperty(value = "查询入参 UserID（手机号链路为空）")
    private Long userId;

    @ApiModelProperty(value = "员工关系总条数")
    private Integer totalCount;

    @ApiModelProperty(value = "员工关系列表（集团下所有企业）")
    private List<EnterpriseEmployeeRelationQueryItem> items;
}
