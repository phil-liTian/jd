package com.abin.mallchat.common.user.domain.vo.request.user;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.Size;

/**
 * Description: 账号密码登录请求
 * Author: phil
 * Date: 2026-09-11
 */
@Data
@ApiModel("账号密码登录请求")
public class AccountLoginReq {

    @ApiModelProperty("账号（用户名）")
    @NotBlank(message = "账号不能为空")
    @Size(max = 20, message = "账号长度不能超过20")
    private String account;

    @ApiModelProperty("密码（明文，仅本地调试用）")
    @NotBlank(message = "密码不能为空")
    private String password;
}
