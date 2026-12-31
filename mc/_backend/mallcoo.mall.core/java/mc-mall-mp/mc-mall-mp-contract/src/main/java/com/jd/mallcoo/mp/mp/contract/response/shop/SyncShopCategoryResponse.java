package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 同步商户业态响应DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "同步商户业态响应")
public class SyncShopCategoryResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "消息")
    private String mess;

    public SyncShopCategoryResponse() {
    }

    public SyncShopCategoryResponse(Boolean success, String mess) {
        this.success = success;
        this.mess = mess;
    }

    public static SyncShopCategoryResponse ok(String mess) {
        return new SyncShopCategoryResponse(true, mess);
    }

    public static SyncShopCategoryResponse fail(String mess) {
        return new SyncShopCategoryResponse(false, mess);
    }
}
