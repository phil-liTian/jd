package com.jd.paas.custom.service.contract.request.enterprise;

import com.jd.paas.custom.service.contract.base.BaseEnterpriseSyncRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import javax.validation.constraints.Pattern;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业等级更新请求（唯一键：统一社会信用代码）
 */
@ApiModel("企业等级更新请求")
@Data
@EqualsAndHashCode(callSuper = true)
public class EnterpriseLevelUpdateRequest extends BaseEnterpriseSyncRequest {

    @ApiModelProperty(value = "统一社会信用代码（18位）", required = true)
    @NotBlank(message = "统一社会信用代码不可为空")
    @Pattern(regexp = "^[0-9A-HJ-NPQRTUWXY]{18}$", message = "统一社会信用代码格式非法")
    private String creditCode;

    @ApiModelProperty(value = "目标企业等级：1-注册企业会员 2-高级企业会员", required = true)
    @NotNull(message = "企业等级不可为空")
    private Integer enterpriseLevel;

    @ApiModelProperty(value = "变更备注（写入等级变更记录）")
    private String remark;
}
