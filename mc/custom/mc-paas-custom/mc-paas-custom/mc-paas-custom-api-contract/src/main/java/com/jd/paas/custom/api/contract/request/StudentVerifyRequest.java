package com.jd.paas.custom.api.contract.request;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

@Data
@ApiModel(description = "学生认证请求")
public class StudentVerifyRequest extends BaseMallIdRequest {

    /**
     * 小程序AppId
     */
    @ApiModelProperty(value = "小程序AppId", required = true)
    private String appId;

    /**
     * 用户授权Code
     */
    @ApiModelProperty(value = "用户授权Code", required = true)
    private String studentCheckCode;

    /**
     * 小程序用户的OpenId
     */
    @ApiModelProperty(value = "miniOpenId", required = true)
    private String miniOpenId;

    /**
     * 邀请人Id
     */
    @ApiModelProperty(value = "邀请人Id")
    private Long inviteUserId;

    /**
     * 扫码带参标识
     */
    @ApiModelProperty(value = "扫码带参标识")
    private String scanParam;
}
