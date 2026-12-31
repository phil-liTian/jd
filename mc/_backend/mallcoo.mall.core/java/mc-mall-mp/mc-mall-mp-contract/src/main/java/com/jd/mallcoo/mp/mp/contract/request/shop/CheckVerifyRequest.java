package com.jd.mallcoo.mp.mp.contract.request.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 检查核销口令请求DTO
 * 对应 .NET ShopController.CheckVerifyRepeatIsExist
 *
 * @author mallcoo
 */
@Data
@Schema(description = "检查核销口令请求")
public class CheckVerifyRequest {

    @Schema(description = "商户ID", required = true)
    private Long shopid;

    @Schema(description = "商场ID", required = true)
    private Long mallId;

    @Schema(description = "核销口令", required = true)
    private String passwordforverify;
}
