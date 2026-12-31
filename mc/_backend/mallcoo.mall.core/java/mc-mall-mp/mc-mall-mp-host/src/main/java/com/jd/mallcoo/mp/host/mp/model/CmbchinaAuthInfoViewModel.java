package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 招商银行开放平台商户账号授权信息ViewModel
 */
@Data
@Schema(description = "招商银行开放平台商户账号授权信息")
public class CmbchinaAuthInfoViewModel {

    /**
     * 主键Id
     */
    @JsonProperty("ID")
    @Schema(description = "主键Id")
    private Long id;

    /**
     * 是否授权
     */
    @JsonProperty("IsAuthorized")
    @Schema(description = "是否授权")
    private Boolean isAuthorized;

    /**
     * 授权账号
     */
    @JsonProperty("AppID")
    @Schema(description = "授权账号")
    private String appID;

    /**
     * 秘钥
     */
    @JsonProperty("AppSecrect")
    @Schema(description = "秘钥")
    private String appSecrect;
}
