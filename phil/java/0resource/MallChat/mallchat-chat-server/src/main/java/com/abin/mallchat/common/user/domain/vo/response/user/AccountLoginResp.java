package com.abin.mallchat.common.user.domain.vo.response.user;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * Description: 账号登录返回体（HTTP 登录后立即返回，WS 登录成功消息复用 {@code WSLoginSuccess}）
 * Author: phil
 * Date: 2026-09-11
 */
@Data
@ApiModel("账号登录返回体")
public class AccountLoginResp {

    @ApiModelProperty("用户id")
    private Long uid;

    @ApiModelProperty("用户名")
    private String name;

    @ApiModelProperty("头像")
    private String avatar;

    @ApiModelProperty("登录凭证，连接 WS 时拼到 URL query")
    private String token;

    @ApiModelProperty("权限 0普通 1管理员")
    private Integer power;

    @ApiModelProperty("是否为新注册用户")
    private Boolean registered;
}
