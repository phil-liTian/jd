package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * C端口令核销接口参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class PasswordVerification_LappParam extends BaseParam {

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商场名称
     */
    @JsonProperty("mallName")
    @Schema(description = "商场名称")
    private String mallName;

    /**
     * 验证码
     */
    @JsonProperty("vcode")
    @Schema(description = "验证码")
    private String vcode;

    /**
     * 口令
     */
    @JsonProperty("password")
    @Schema(description = "口令")
    private String password;

    /**
     * 用户ID
     */
    @JsonProperty("uid")
    @Schema(description = "用户ID")
    private Long uid;

    /**
     * 核销渠道
     *
     * <p>枚举类型: VerificationSource</p>
     */
    @JsonProperty("verificationSource")
    @Schema(description = "核销渠道")
    private Integer verificationSource;
}
