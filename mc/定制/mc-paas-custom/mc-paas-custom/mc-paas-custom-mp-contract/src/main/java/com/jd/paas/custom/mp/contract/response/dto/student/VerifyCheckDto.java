package com.jd.paas.custom.mp.contract.response.dto.student;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 11:46
 * @Desc 校验结果
 */
@ApiModel(value = "校验结果")
@Data
public class VerifyCheckDto {
    /**
     * 认证状态 0:未认证 1:已认证 2:用户不存在 3:会员卡不存在
     */
    @ApiModelProperty(value = "认证状态 0:未认证 1:已认证 2:用户不存在 3:会员卡不存在")
    private Integer verifyStatus;

    /**
     * 认证状态描述
     */
    @ApiModelProperty(value = "认证状态描述")
    private String verifyStatusDesc;

    /**
     * 认证有效期-开始
     */
    @ApiModelProperty(value = "认证有效期-开始")
    private LocalDateTime startTime;

    /**
     * 认证有效期-结束
     */
    @ApiModelProperty(value = "认证有效期-结束")
    private LocalDateTime endTime;
}
