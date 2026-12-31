package com.jd.mallcoo.mp.host.mp.contract.response.mallcategory;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 修改业态权重响应DTO
 * 对应 .NET MallCategoryController.ChangeRank 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "修改业态权重响应")
public class ChangeRankResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static ChangeRankResponse success() {
        ChangeRankResponse response = new ChangeRankResponse();
        response.setSuccess(true);
        return response;
    }

    public static ChangeRankResponse fail(String err) {
        ChangeRankResponse response = new ChangeRankResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
