package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * APP广告保存响应
 */
@Data
@Schema(description = "APP广告保存响应")
public class AppAdvertisementSaveResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static AppAdvertisementSaveResponse success() {
        AppAdvertisementSaveResponse response = new AppAdvertisementSaveResponse();
        response.setSuccess(true);
        response.setErr("");
        return response;
    }

    public static AppAdvertisementSaveResponse fail(String message) {
        AppAdvertisementSaveResponse response = new AppAdvertisementSaveResponse();
        response.setSuccess(false);
        response.setErr(message);
        return response;
    }
}
