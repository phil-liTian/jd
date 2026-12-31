package com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团券分配至商场设置列表分页 入参DTO
 */
@Data
@Schema(description = "集团券分配至商场设置列表分页 入参DTO")
public class GetRuleDistribPageView {

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    /**
     * 集团券模板ID
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID")
    private Long groupRuleID;

    /**
     * 批量分配库存选择的商场ID集合
     */
    @JsonProperty("ChosenMallIDList")
    @Schema(description = "批量分配库存选择的商场ID集合")
    private List<Long> chosenMallIDList;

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
