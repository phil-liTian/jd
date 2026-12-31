package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 检测广告名称响应
 */
@Data
@Schema(description = "检测广告名称响应")
public class CheckAdvertisementNameResponse {

    @Schema(description = "是否通过验证")
    private Boolean valid;

    public static CheckAdvertisementNameResponse success() {
        CheckAdvertisementNameResponse response = new CheckAdvertisementNameResponse();
        response.setValid(true);
        return response;
    }

    public static CheckAdvertisementNameResponse fail() {
        CheckAdvertisementNameResponse response = new CheckAdvertisementNameResponse();
        response.setValid(false);
        return response;
    }
}
