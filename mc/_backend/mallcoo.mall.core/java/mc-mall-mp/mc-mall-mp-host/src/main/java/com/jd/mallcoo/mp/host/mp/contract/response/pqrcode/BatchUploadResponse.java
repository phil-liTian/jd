package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 批量上传响应
 * 对应 C#: Upload返回
 */
@Data
@Schema(description = "批量上传响应")
public class BatchUploadResponse {

    @Schema(description = "是否成功")
    private Boolean isSuccess;

    @Schema(description = "错误信息")
    private String err;

    @Schema(description = "上传的数据JSON")
    private String data;
}
