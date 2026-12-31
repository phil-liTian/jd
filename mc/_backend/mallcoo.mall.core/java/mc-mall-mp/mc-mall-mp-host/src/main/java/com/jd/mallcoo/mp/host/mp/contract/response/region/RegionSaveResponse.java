package com.jd.mallcoo.mp.host.mp.contract.response.region;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 区域保存响应
 * 对应 .NET RegionController.RegionSave 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "区域保存响应")
public class RegionSaveResponse {

    @Schema(description = "状态码：0-失败，1-成功")
    private Integer code;

    @Schema(description = "消息")
    private String mess;

    public static RegionSaveResponse success() {
        RegionSaveResponse response = new RegionSaveResponse();
        response.setCode(1);
        return response;
    }

    public static RegionSaveResponse fail(String message) {
        RegionSaveResponse response = new RegionSaveResponse();
        response.setCode(0);
        response.setMess(message);
        return response;
    }
}
