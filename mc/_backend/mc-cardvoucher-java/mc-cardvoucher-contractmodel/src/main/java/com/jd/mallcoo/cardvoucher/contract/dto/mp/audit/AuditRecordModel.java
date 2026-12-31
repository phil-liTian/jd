package com.jd.mallcoo.cardvoucher.contract.dto.mp.audit;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 审核记录Model
 */
@Data
@Schema(description = "审核记录Model")
public class AuditRecordModel {

    /**
     * 审核结果
     * <p>枚举类型: ActiveStatus</p>
     */
    @JsonProperty("ResultStatus")
    @Schema(description = "审核结果")
    private Integer resultStatus;

    /**
     * 审核结果描述
     */
    @JsonProperty("ResultStatusDesc")
    @Schema(description = "审核结果描述")
    private String resultStatusDesc;

    /**
     * 审核意见
     */
    @JsonProperty("Opinion")
    @Schema(description = "审核意见")
    private String opinion;

    /**
     * 是否已处理（true：已处理，false：未处理）
     */
    @JsonProperty("IsProcessed")
    @Schema(description = "是否已处理（true：已处理，false：未处理）")
    private Boolean isProcessed;

    /**
     * 创建人名
     */
    @JsonProperty("CreateName")
    @Schema(description = "创建人名")
    private String createName;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;
}
