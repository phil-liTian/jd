package com.jd.paas.custom.service.contract.response.enterprise;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDate;

/**
 * @Author Liu-Peng
 * @Date 2026/9/1
 * @Desc 企业员工关系查询条目（单个企业维度）
 */
@ApiModel("企业员工关系查询条目")
@Data
public class EnterpriseEmployeeRelationQueryItem {

    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    @ApiModelProperty(value = "统一社会信用代码")
    private String creditCode;

    @ApiModelProperty(value = "企业名称")
    private String enterpriseName;

    @ApiModelProperty(value = "员工手机号")
    private String mobile;

    @ApiModelProperty(value = "用户姓名")
    private String userName;

    @ApiModelProperty(value = "员工工号")
    private String employeeNo;

    @ApiModelProperty(value = "岗位信息")
    private String position;

    @ApiModelProperty(value = "入职时间（yyyy-MM-dd）")
    private LocalDate entryTime;

    @ApiModelProperty(value = "关系状态 1:在职 2:非企业员工")
    private Integer relationStatus;
}
