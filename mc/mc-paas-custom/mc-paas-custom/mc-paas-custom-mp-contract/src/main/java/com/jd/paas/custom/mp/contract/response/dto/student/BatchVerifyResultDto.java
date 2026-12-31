package com.jd.paas.custom.mp.contract.response.dto.student;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 14:05
 * @Desc 批量认证结果
 */
@ApiModel(value = "批量认证结果")
@Data
public class BatchVerifyResultDto {
    /**
     * 总数量
     */
    @ApiModelProperty(value = "总数量")
    private int total;

    /**
     * 成功数量
     */
    @ApiModelProperty(value = "成功数量")
    private int success;

    /**
     * 失败数量
     */
    @ApiModelProperty(value = "失败数量")
    private int fail;

    /**
     * 提示消息
     */
    @ApiModelProperty(value = "提示消息")
    private String message;

}
