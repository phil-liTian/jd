package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存全部业态图标响应DTO
 * 对应 .NET MallCategoryController.DoEditAllIcon 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存全部业态图标响应")
public class DoEditAllIconResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static DoEditAllIconResponse success() {
        DoEditAllIconResponse response = new DoEditAllIconResponse();
        response.setSuccess(true);
        return response;
    }

    public static DoEditAllIconResponse fail(String err) {
        DoEditAllIconResponse response = new DoEditAllIconResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
