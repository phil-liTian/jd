package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 检测广告时间响应
 */
@Data
@Schema(description = "检测广告时间响应")
public class CheckStartTimeResponse {

    @Schema(description = "是否通过验证")
    private Boolean valid;

    public static CheckStartTimeResponse success() {
        CheckStartTimeResponse response = new CheckStartTimeResponse();
        response.setValid(true);
        return response;
    }

    public static CheckStartTimeResponse fail() {
        CheckStartTimeResponse response = new CheckStartTimeResponse();
        response.setValid(false);
        return response;
    }
}
