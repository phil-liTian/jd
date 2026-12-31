package com.jd.paas.custom.service.contract.request.enterprise;

import com.jd.paas.custom.service.contract.base.BaseEnterpriseSyncRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.Pattern;

/**
 * @Author Liu-Peng
 * @Date 2026/8/28
 * @Desc 企业黑名单查询请求（唯一键：统一社会信用代码）
 */
@ApiModel("企业黑名单查询请求")
@Data
@EqualsAndHashCode(callSuper = true)
public class EnterpriseBlackQueryRequest extends BaseEnterpriseSyncRequest {

    @ApiModelProperty(value = "统一社会信用代码（18位）", required = true)
    @NotBlank(message = "统一社会信用代码不可为空")
    @Pattern(regexp = "^[0-9A-HJ-NPQRTUWXY]{18}$", message = "统一社会信用代码格式非法")
    private String creditCode;
}
