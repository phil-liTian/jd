package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 删除业态响应DTO
 * 对应 .NET MallCategoryController.DeleteMallCategory 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "删除业态响应")
public class DeleteMallCategoryResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static DeleteMallCategoryResponse success() {
        DeleteMallCategoryResponse response = new DeleteMallCategoryResponse();
        response.setSuccess(true);
        return response;
    }

    public static DeleteMallCategoryResponse fail(String err) {
        DeleteMallCategoryResponse response = new DeleteMallCategoryResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
