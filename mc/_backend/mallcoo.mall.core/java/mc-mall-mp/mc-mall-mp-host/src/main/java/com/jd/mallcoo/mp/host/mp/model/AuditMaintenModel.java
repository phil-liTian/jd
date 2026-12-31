package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 审核前展示的信息
 */
@Data
@Schema(description = "审核前展示的信息")
public class AuditMaintenModel {

    /**
     * 维保ID
     */
    @JsonProperty("ID")
    @Schema(description = "维保ID")
    private Long id;

    /**
     * 开始时间
     */
    @JsonProperty("StarTime")
    @Schema(description = "开始时间")
    private String starTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "结束时间")
    private String endTime;

    /**
     * 年限Or时限
     */
    @JsonProperty("UnitCountStr")
    @Schema(description = "年限Or时限")
    private String unitCountStr;

    /**
     * 缴纳费用
     */
    @JsonProperty("Money")
    @Schema(description = "缴纳费用")
    private String money;

    /**
     * 合同编号Or延期理由
     */
    @JsonProperty("Desc")
    @Schema(description = "合同编号Or延期理由")
    private String desc;
}
