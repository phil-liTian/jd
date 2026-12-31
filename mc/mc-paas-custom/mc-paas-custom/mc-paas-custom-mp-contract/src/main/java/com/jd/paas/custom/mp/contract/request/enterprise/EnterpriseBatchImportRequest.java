package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入提交请求
 */
@Data
public class EnterpriseBatchImportRequest extends BaseMallIdRequest {
    /**
     * 集团ID（集团层必传）
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 上传文件URL（文件中心路径）
     */
    @NotBlank(message = "文件不能为空")
    @ApiModelProperty(value = "上传文件URL", required = true)
    private String fileUrl;

    /**
     * 上传文件名称
     */
    @NotBlank(message = "文件名称不能为空")
    @ApiModelProperty(value = "上传文件名称", required = true)
    private String fileName;
}
