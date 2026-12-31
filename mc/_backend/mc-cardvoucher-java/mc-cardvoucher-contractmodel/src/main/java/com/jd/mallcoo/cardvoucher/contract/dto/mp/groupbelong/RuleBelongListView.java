package com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券分配管理列表查询条件DTO
 */
@Data
@Schema(description = "券分配管理列表查询条件DTO")
public class RuleBelongListView {

    /**
     * 集团券模板ID
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID")
    private Long groupRuleID;

    /**
     * 券模板主键ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "券模板主键ID")
    private Long ruleID;

    /**
     * 接受分配商场ID集合
     */
    @JsonProperty("DistributeMallIDList")
    @Schema(description = "接受分配商场ID集合")
    private List<Long> distributeMallIDList;

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    /**
     * 当前页码
     */
    @JsonProperty("PageIndex")
    @Schema(description = "当前页码")
    private Integer pageIndex;

    /**
     * 显示条数
     */
    @JsonProperty("PageSize")
    @Schema(description = "显示条数")
    private Integer pageSize;
}
