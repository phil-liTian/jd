package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 业态启用/禁用响应DTO
 * 对应 .NET MallCategoryController.ChangeEnabledStatus/ChangeDisabledStatus 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "业态启用/禁用响应")
public class ChangeEnabledStatusResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static ChangeEnabledStatusResponse success() {
        ChangeEnabledStatusResponse response = new ChangeEnabledStatusResponse();
        response.setSuccess(true);
        return response;
    }

    public static ChangeEnabledStatusResponse fail(String err) {
        ChangeEnabledStatusResponse response = new ChangeEnabledStatusResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
