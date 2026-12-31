package com.jd.paas.custom.mp.contract.request.student;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 11:45
 * @Desc 用户认证请求
 */
@Data
public class UserVerifyRequest extends BaseMallIdRequest {
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    private String mobile;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 用户id
     */
    @JsonIgnore
    private Long userId;
}
