package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 导入第三方券码结果（JSON 字段名兼容原 Map 返回）
 */
@Data
public class ImportThirdVCodeModel {

    /**
     * 失败的券码集合（原字段名 data）
     */
    @JsonProperty("data")
    @Schema(description = "失败的券码集合")
    private List<ImportThirdVCodeFailItem> failList;

    /**
     * 总数量（原字段名 ocount）
     */
    @JsonProperty("ocount")
    @Schema(description = "总数量")
    private Integer sumCount;

    /**
     * 重复数量（原字段名 rpeatCount）
     */
    @JsonProperty("rpeatCount")
    @Schema(description = "重复数量")
    private Integer repeatCount;

    /**
     * 失败数量（原字段名 errCount）
     */
    @JsonProperty("errCount")
    @Schema(description = "失败数量")
    private Integer failCount;

    /**
     * 成功数量（原字段名 suCount）
     */
    @JsonProperty("suCount")
    @Schema(description = "成功数量")
    private Integer successCount;
}
