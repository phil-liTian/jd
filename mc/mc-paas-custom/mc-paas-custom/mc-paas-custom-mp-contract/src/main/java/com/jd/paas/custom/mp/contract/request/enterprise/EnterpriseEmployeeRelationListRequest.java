package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业员工关系列表请求
 */
@Data
public class EnterpriseEmployeeRelationListRequest extends BasePageRequest {
    /**
     * 集团ID（集团层必传；项目层由 mallId 反查）
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 企业ID
     */
    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    /**
     * 员工手机号（精准查询）
     */
    @ApiModelProperty(value = "员工手机号")
    private String mobile;

    /**
     * 员工工号（精准查询）
     */
    @ApiModelProperty(value = "员工工号")
    private String employeeNo;

    /**
     * 关系状态 1:在职 2:非企业员工 0:不限（默认在职）
     */
    @ApiModelProperty(value = "关系状态 1:在职 2:非企业员工 0:不限")
    private Integer relationStatus;
}
