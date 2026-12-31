package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 业态状态修改响应DTO
 * 对应 .NET MallCategoryController.ChangeStatus 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "业态状态修改响应")
public class ChangeStatusResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static ChangeStatusResponse success() {
        ChangeStatusResponse response = new ChangeStatusResponse();
        response.setSuccess(true);
        return response;
    }

    public static ChangeStatusResponse fail(String err) {
        ChangeStatusResponse response = new ChangeStatusResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
