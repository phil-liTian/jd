package com.jd.paas.custom.service.contract.response.enterprise;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业员工关系同步失败明细
 */
@ApiModel("企业员工关系同步失败明细")
@Data
public class EnterpriseEmployeeRelationSyncFailDetail {

    @ApiModelProperty(value = "用户手机号")
    private String mobile;

    @ApiModelProperty(value = "失败原因")
    private String reason;

    public EnterpriseEmployeeRelationSyncFailDetail() {
    }

    public EnterpriseEmployeeRelationSyncFailDetail(String mobile, String reason) {
        this.mobile = mobile;
        this.reason = reason;
    }
}
