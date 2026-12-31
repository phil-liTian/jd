package com.jd.paas.custom.service.contract.request.enterprise;

import com.jd.paas.custom.service.contract.base.BaseEnterpriseSyncRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

import javax.validation.Valid;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.Pattern;
import java.util.List;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业员工关系同步请求（联合唯一键：统一社会信用代码 + 用户手机号）
 */
@ApiModel("企业员工关系同步请求")
@Data
@EqualsAndHashCode(callSuper = true)
public class EnterpriseEmployeeRelationSyncRequest extends BaseEnterpriseSyncRequest {

    @ApiModelProperty(value = "统一社会信用代码（18位，定位企业）", required = true)
    @NotBlank(message = "统一社会信用代码不可为空")
    @Pattern(regexp = "^[0-9A-HJ-NPQRTUWXY]{18}$", message = "统一社会信用代码格式非法")
    private String creditCode;

    @ApiModelProperty(value = "员工关系同步条目集合", required = true)
    @NotEmpty(message = "员工关系同步条目不可为空")
    @Valid
    private List<EnterpriseEmployeeRelationSyncItem> items;
}
