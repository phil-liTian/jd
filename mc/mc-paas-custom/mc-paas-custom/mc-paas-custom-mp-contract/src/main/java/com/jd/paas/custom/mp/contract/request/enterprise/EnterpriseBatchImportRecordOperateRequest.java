package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import javax.validation.constraints.NotNull;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入记录操作请求（取消等）
 */
@Data
public class EnterpriseBatchImportRecordOperateRequest extends BaseMallIdRequest {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 导入记录ID
     */
    @NotNull(message = "记录ID不能为空")
    @ApiModelProperty(value = "导入记录ID", required = true)
    private Long id;
}
