package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 初始化商户电话列表响应DTO
 * 对应 .NET ShopController.InitShopTelphoneList
 *
 * @author mallcoo
 */
@Data
@Schema(description = "初始化商户电话列表响应")
public class InitTelphoneResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息/结果信息")
    private String err;

    public InitTelphoneResponse() {
    }

    public InitTelphoneResponse(Boolean success, String err) {
        this.success = success;
        this.err = err;
    }

    public static InitTelphoneResponse ok(String message) {
        return new InitTelphoneResponse(true, message);
    }

    public static InitTelphoneResponse fail(String err) {
        return new InitTelphoneResponse(false, err);
    }
}
