package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导入第三方券码失败项（JSON 结构与 FailVCode 保持一致）
 */
@Data
public class ImportThirdVCodeFailItem {

    @JsonProperty("VCode")
    @Schema(description = "券码")
    private VCodeItem vCode;

    @JsonProperty("Message")
    @Schema(description = "错误信息")
    private String message;

    @Data
    public static class VCodeItem {
        @JsonProperty("Code")
        @Schema(description = "券码")
        private String code;
    }
}
