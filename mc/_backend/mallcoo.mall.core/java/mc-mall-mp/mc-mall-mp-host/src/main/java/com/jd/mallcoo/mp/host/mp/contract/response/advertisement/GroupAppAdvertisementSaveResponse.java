package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团APP广告保存响应
 */
@Data
@Schema(description = "集团APP广告保存响应")
public class GroupAppAdvertisementSaveResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static GroupAppAdvertisementSaveResponse success() {
        GroupAppAdvertisementSaveResponse response = new GroupAppAdvertisementSaveResponse();
        response.setSuccess(true);
        response.setErr("");
        return response;
    }

    public static GroupAppAdvertisementSaveResponse fail(String message) {
        GroupAppAdvertisementSaveResponse response = new GroupAppAdvertisementSaveResponse();
        response.setSuccess(false);
        response.setErr(message);
        return response;
    }
}
