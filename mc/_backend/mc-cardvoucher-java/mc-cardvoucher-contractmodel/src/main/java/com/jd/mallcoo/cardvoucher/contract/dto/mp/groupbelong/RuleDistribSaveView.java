package com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 保存集团券分配设置 入参DTO
 */
@Data
public class RuleDistribSaveView {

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
     * 商场增加库存集合
     */
    @JsonProperty("MallStoreAddList")
    @Schema(description = "商场增加库存集合")
    private List<MallStoreAddModel> mallStoreAddList;
}
