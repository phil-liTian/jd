package com.jd.mallcoo.mp.host.mp.contract.response.mallregapply;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存审核信息响应DTO
 * 对应 MallRegApplyController.SaveAuditInfo 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存审核信息响应")
public class SaveAuditInfoResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static SaveAuditInfoResponse success() {
        SaveAuditInfoResponse response = new SaveAuditInfoResponse();
        response.setSuccess(true);
        response.setErr("");
        return response;
    }

    public static SaveAuditInfoResponse fail(String err) {
        SaveAuditInfoResponse response = new SaveAuditInfoResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
