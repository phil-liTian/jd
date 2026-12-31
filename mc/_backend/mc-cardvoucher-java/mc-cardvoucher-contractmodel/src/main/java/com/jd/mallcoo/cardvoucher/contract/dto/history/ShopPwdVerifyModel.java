package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户口令
 */
@Data
@Schema(description = "商户口令")
public class ShopPwdVerifyModel {

    /**
     * 商户ID
     */
    @JsonProperty("ID")
    @Schema(description = "商户ID")
    private Long id;

    /**
     * 核销口令
     */
    @JsonProperty("Password")
    @Schema(description = "核销口令")
    private String password;
}
