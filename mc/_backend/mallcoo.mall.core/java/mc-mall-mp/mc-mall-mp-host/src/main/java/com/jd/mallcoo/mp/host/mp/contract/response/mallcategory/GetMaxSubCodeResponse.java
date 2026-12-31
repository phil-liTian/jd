package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取最大子级编号响应DTO
 * 对应 .NET MallCategoryController.GetMaxSubCode 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取最大子级编号响应")
public class GetMaxSubCodeResponse {

    @Schema(description = "是否成功(0=失败, 1=成功)")
    private Integer success;

    @Schema(description = "最大编号")
    private Integer maxCode;

    @Schema(description = "错误信息")
    private String err;

    public static GetMaxSubCodeResponse success(Integer maxCode) {
        GetMaxSubCodeResponse response = new GetMaxSubCodeResponse();
        response.setSuccess(1);
        response.setMaxCode(maxCode);
        return response;
    }

    public static GetMaxSubCodeResponse fail(String err) {
        GetMaxSubCodeResponse response = new GetMaxSubCodeResponse();
        response.setSuccess(0);
        response.setErr(err);
        return response;
    }
}
