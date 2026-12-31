package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import javax.validation.constraints.NotNull;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 标记员工离职请求
 */
@Data
public class MarkEmployeeRelationResignRequest extends BaseMallIdRequest {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 关系记录ID
     */
    @NotNull(message = "关系记录ID不能为空")
    @ApiModelProperty(value = "关系记录ID", required = true)
    private Long id;

    /**
     * 企业ID
     */
    @NotNull(message = "企业ID不能为空")
    @ApiModelProperty(value = "企业ID", required = true)
    private Long enterpriseId;
}
