package com.jd.mallcoo.cardvoucher.dto.v1.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.openapi.entity.FailVCode;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 导入第三方券码 出参
 */
@Data
@Schema(description = "导入第三方券码 出参")
public class ThirdVCodeBatchAddModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 总数据量
     */
    @JsonProperty("SumCount")
    @Schema(description = "总数据量")
    private Integer sumCount;

    /**
     * 失败的数量
     */
    @JsonProperty("FailureCount")
    @Schema(description = "失败的数量")
    private Integer failureCount;

    /**
     * 失败的券码集合
     */
    @JsonProperty("FailureList")
    @Schema(description = "失败的券码集合")
    private List<FailVCode> failureList;

    /**
     * 成功的数量
     */
    @JsonProperty("SuccessCount")
    @Schema(description = "成功的数量")
    private Integer successCount;
}
