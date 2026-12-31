package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 操作响应DTO（通用success/err模式）
 * 用于UpdateShopStatus, UpdateShopShelfOff, FrozenShop, ChangeStatus, ChangeRank等接口
 *
 * @author mallcoo
 */
@Data
@Schema(description = "操作响应")
public class ShopOperationResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public ShopOperationResponse() {
    }

    public ShopOperationResponse(Boolean success) {
        this.success = success;
    }

    public ShopOperationResponse(Boolean success, String err) {
        this.success = success;
        this.err = err;
    }

    public static ShopOperationResponse ok() {
        return new ShopOperationResponse(true, "");
    }

    public static ShopOperationResponse ok(String message) {
        return new ShopOperationResponse(true, message);
    }

    public static ShopOperationResponse fail(String err) {
        return new ShopOperationResponse(false, err);
    }
}
