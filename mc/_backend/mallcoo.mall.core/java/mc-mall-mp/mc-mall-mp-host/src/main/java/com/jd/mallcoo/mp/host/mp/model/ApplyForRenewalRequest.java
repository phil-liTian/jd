package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 续保
 */
@Data
@Schema(description = "续保请求")
public class ApplyForRenewalRequest {

    /**
     * 维保ID
     */
    @JsonProperty("ID")
    @Schema(description = "维保ID")
    private Long id;

    /**
     * 维保开始日期
     */
    @JsonProperty("StartTime")
    @Schema(description = "维保开始日期")
    private LocalDateTime startTime;

    /**
     * 维保结束日期
     */
    @JsonProperty("EndTime")
    @Schema(description = "维保结束日期")
    private LocalDateTime endTime;

    /**
     * 维保周期|延期天数
     */
    @JsonProperty("UnitCount")
    @Schema(description = "维保周期|延期天数")
    private Integer unitCount;

    /**
     * 金额（元）
     */
    @JsonProperty("Money")
    @Schema(description = "金额（元）")
    private BigDecimal money;

    /**
     * 编号or理由
     */
    @JsonProperty("Desc")
    @Schema(description = "编号or理由")
    private String desc;

    /**
     * 合同编号
     */
    @JsonProperty("ContractNumber")
    @Schema(description = "合同编号")
    private String contractNumber;
}
