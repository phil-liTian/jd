package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 新增企业员工关系请求
 */
@Data
public class AddEnterpriseEmployeeRelationRequest extends BaseMallIdRequest {
    /**
     * 集团ID（集团层必传）
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 企业ID
     */
    @NotNull(message = "企业ID不能为空")
    @ApiModelProperty(value = "企业ID", required = true)
    private Long enterpriseId;

    /**
     * 员工手机号
     */
    @NotBlank(message = "手机号不能为空")
    @ApiModelProperty(value = "员工手机号", required = true)
    private String mobile;

    /**
     * 员工姓名
     */
    @ApiModelProperty(value = "员工姓名")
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
}
