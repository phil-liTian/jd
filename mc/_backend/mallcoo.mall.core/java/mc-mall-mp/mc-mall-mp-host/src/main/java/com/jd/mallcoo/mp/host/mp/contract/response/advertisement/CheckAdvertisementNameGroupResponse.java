package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 检测集团广告名称响应
 */
@Data
@Schema(description = "检测集团广告名称响应")
public class CheckAdvertisementNameGroupResponse {

    @Schema(description = "是否通过验证")
    private Boolean valid;

    public static CheckAdvertisementNameGroupResponse success() {
        CheckAdvertisementNameGroupResponse response = new CheckAdvertisementNameGroupResponse();
        response.setValid(true);
        return response;
    }

    public static CheckAdvertisementNameGroupResponse fail() {
        CheckAdvertisementNameGroupResponse response = new CheckAdvertisementNameGroupResponse();
        response.setValid(false);
        return response;
    }
}
