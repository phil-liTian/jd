package com.jd.paas.custom.mp.contract.response.dto.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDate;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业员工关系DTO
 */
@Data
public class EnterpriseEmployeeRelationDTO extends BaseDTO {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 企业ID
     */
    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    /**
     * 员工手机号
     */
    @ApiModelProperty(value = "员工手机号")
    private String mobile;

    /**
     * 用户姓名（可能为空）
     */
    @ApiModelProperty(value = "用户姓名")
    private String userName;

    /**
     * 员工工号
     */
    @ApiModelProperty(value = "员工工号")
    private String employeeNo;

    /**
     * 岗位信息
     */
    @ApiModelProperty(value = "岗位信息")
    private String position;

    /**
     * 入职时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    @ApiModelProperty(value = "入职时间")
    private LocalDate entryTime;

    /**
     * 关系状态 1:在职 2:非企业员工
     */
    @ApiModelProperty(value = "关系状态")
    private Integer relationStatus;
}
