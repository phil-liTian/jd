package com.jd.mallcoo.mp.host.mp.contract.response.mallregapply;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存申请信息响应DTO
 * 对应 MallRegApplyController.SaveApplyInfo 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存申请信息响应")
public class SaveApplyInfoResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "商场ID")
    private Long mid;

    @Schema(description = "错误信息")
    private String err;

    public static SaveApplyInfoResponse success(Long mid) {
        SaveApplyInfoResponse response = new SaveApplyInfoResponse();
        response.setSuccess(true);
        response.setMid(mid);
        response.setErr("");
        return response;
    }

    public static SaveApplyInfoResponse fail(String err) {
        SaveApplyInfoResponse response = new SaveApplyInfoResponse();
        response.setSuccess(false);
        response.setMid(0L);
        response.setErr(err);
        return response;
    }
}
