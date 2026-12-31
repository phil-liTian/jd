package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 业态检查响应DTO
 * 对应 .NET MallCategoryController.Check 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "业态检查响应")
public class MallCategoryCheckResponse {

    @Schema(description = "检查结果(-1=存在业态, 1=无业态, 0=失败)")
    private Integer success;

    @Schema(description = "错误信息")
    private String err;

    public static MallCategoryCheckResponse exists() {
        MallCategoryCheckResponse response = new MallCategoryCheckResponse();
        response.setSuccess(-1);
        return response;
    }

    public static MallCategoryCheckResponse notExists() {
        MallCategoryCheckResponse response = new MallCategoryCheckResponse();
        response.setSuccess(1);
        return response;
    }

    public static MallCategoryCheckResponse fail(String err) {
        MallCategoryCheckResponse response = new MallCategoryCheckResponse();
        response.setSuccess(0);
        response.setErr(err);
        return response;
    }
}
