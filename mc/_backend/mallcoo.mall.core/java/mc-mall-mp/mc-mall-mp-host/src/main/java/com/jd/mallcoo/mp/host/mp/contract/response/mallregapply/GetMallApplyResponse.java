package com.jd.mallcoo.mp.host.mp.contract.response.mallregapply;

import com.jd.mallcoo.mp.pojo.entity.app.MallApply;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取商场申请信息响应DTO
 * 对应 MallRegApplyController.GetMallApply 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取商场申请信息响应")
public class GetMallApplyResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "商场申请信息")
    private MallApply mallApply;

    @Schema(description = "错误信息")
    private String err;

    public static GetMallApplyResponse success(MallApply mallApply) {
        GetMallApplyResponse response = new GetMallApplyResponse();
        response.setSuccess(true);
        response.setMallApply(mallApply);
        response.setErr("");
        return response;
    }

    public static GetMallApplyResponse fail(String err) {
        GetMallApplyResponse response = new GetMallApplyResponse();
        response.setSuccess(false);
        response.setMallApply(null);
        response.setErr(err);
        return response;
    }
}
