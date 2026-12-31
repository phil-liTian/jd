package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

import javax.validation.constraints.NotNull;

/**
 * @Author Liu-Peng
 * @Date 2026/8/28
 * @Desc 企业黑名单编辑请求（0:非黑名单 1:黑名单）
 */
@ApiModel("企业黑名单编辑请求")
@Data
@EqualsAndHashCode(callSuper = true)
public class EditEnterpriseBlackFlagRequest extends BaseMallIdRequest {
    /**
     * 企业ID
     */
    @NotNull(message = "企业ID不能为空")
    @ApiModelProperty(value = "企业ID", required = true)
    private Long id;

    /**
     * 集团ID（集团层必传）
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 是否黑名单 0:非黑名单 1:黑名单
     */
    @NotNull(message = "黑名单标识不能为空")
    @ApiModelProperty(value = "是否黑名单 0:非黑名单 1:黑名单", required = true, allowableValues = "0,1")
    private Integer blackFlag;
}
