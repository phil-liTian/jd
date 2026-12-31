package com.jd.paas.custom.service.contract.request.enterprise;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import javax.validation.constraints.Pattern;
import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业员工关系同步条目（联合唯一键：企业 + 用户手机号）
 */
@ApiModel("企业员工关系同步条目")
@Data
public class EnterpriseEmployeeRelationSyncItem {

    @ApiModelProperty(value = "用户手机号（11位，联合唯一键）", required = true)
    @NotBlank(message = "手机号不可为空")
    @Pattern(regexp = "^1[3-9]\\d{9}$", message = "手机号格式非法")
    private String mobile;

    @ApiModelProperty(value = "员工姓名")
    private String userName;

    @ApiModelProperty(value = "员工工号")
    private String employeeNo;

    @ApiModelProperty(value = "岗位")
    private String position;

    @ApiModelProperty(value = "入职时间")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate entryTime;

    @ApiModelProperty(value = "关系状态：1-在职 2-已离职（映射为非企业员工）", required = true)
    @NotNull(message = "关系状态不可为空")
    private Integer relationStatus;
}
