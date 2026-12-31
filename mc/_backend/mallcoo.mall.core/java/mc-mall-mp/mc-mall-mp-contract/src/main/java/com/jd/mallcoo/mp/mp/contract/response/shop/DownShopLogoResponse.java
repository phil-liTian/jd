package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 下载Logo响应DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "下载Logo响应")
public class DownShopLogoResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "消息")
    private String mess;

    public DownShopLogoResponse() {
    }

    public DownShopLogoResponse(Boolean success, String mess) {
        this.success = success;
        this.mess = mess;
    }

    public static DownShopLogoResponse ok(String mess) {
        return new DownShopLogoResponse(true, mess);
    }

    public static DownShopLogoResponse fail(String mess) {
        return new DownShopLogoResponse(false, mess);
    }
}
