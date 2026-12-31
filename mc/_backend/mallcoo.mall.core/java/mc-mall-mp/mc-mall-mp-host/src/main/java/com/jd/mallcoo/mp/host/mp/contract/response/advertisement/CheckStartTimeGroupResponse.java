package com.jd.mallcoo.mp.host.mp.contract.response.advertisement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 检测集团广告时间响应
 */
@Data
@Schema(description = "检测集团广告时间响应")
public class CheckStartTimeGroupResponse {

    @Schema(description = "是否通过验证")
    private Boolean valid;

    public static CheckStartTimeGroupResponse success() {
        CheckStartTimeGroupResponse response = new CheckStartTimeGroupResponse();
        response.setValid(true);
        return response;
    }

    public static CheckStartTimeGroupResponse fail() {
        CheckStartTimeGroupResponse response = new CheckStartTimeGroupResponse();
        response.setValid(false);
        return response;
    }
}
