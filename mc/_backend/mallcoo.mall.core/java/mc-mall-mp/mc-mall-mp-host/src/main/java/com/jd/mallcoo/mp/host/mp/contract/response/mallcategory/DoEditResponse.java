package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 业态保存响应DTO
 * 对应 .NET MallCategoryController.DoEdit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "业态保存响应")
public class DoEditResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static DoEditResponse success() {
        DoEditResponse response = new DoEditResponse();
        response.setSuccess(true);
        return response;
    }

    public static DoEditResponse fail(String err) {
        DoEditResponse response = new DoEditResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
