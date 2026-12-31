package com.jd.paas.custom.service.contract.response.enterprise;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业档案同步响应
 */
@ApiModel("企业档案同步响应")
@Data
public class EnterpriseArchiveSyncResponse {

    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    @ApiModelProperty(value = "统一社会信用代码")
    private String creditCode;

    @ApiModelProperty(value = "操作类型：CREATE-新增 UPDATE-更新")
    private String operationType;

    public EnterpriseArchiveSyncResponse() {
    }

    public EnterpriseArchiveSyncResponse(Long enterpriseId, String creditCode, String operationType) {
        this.enterpriseId = enterpriseId;
        this.creditCode = creditCode;
        this.operationType = operationType;
    }
}
