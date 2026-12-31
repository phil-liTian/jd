package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 审核入参
 */
@Data
@Schema(description = "维保审核请求")
public class MaintenanceAuditRequest {

    /**
     * 维保ID
     */
    @JsonProperty("ID")
    @Schema(description = "维保ID")
    private Long id;

    /**
     * 维保历史记录ID
     */
    @JsonProperty("HistoryID")
    @Schema(description = "维保历史记录ID")
    private Long historyID;

    /**
     * 审核结果
     */
    @JsonProperty("AuditResult")
    @Schema(description = "审核结果")
    private Boolean auditResult;

    /**
     * 审核意见
     */
    @JsonProperty("Desc")
    @Schema(description = "审核意见")
    private String desc;

    /**
     * 单位数量（年/天）
     */
    @JsonProperty("UnitCount")
    @Schema(description = "单位数量")
    private Integer unitCount;

    /**
     * 合同号
     */
    @JsonProperty("ContractNumber")
    @Schema(description = "合同号")
    private String contractNumber;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    @Schema(description = "备注")
    private String remark;
}
