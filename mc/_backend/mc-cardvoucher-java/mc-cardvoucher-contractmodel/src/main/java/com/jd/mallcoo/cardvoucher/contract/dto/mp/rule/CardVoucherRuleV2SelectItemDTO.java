package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 选券组件列表项（V2）
 */
@Data
@Schema(description = "选券组件列表项")
public class CardVoucherRuleV2SelectItemDTO {

    @Schema(description = "券模板ID")
    private long id;

    @Schema(description = "券类型")
    private int type;

    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "券创建方类型")
    private int createNodeType;

    @Schema(description = "券创建方ID")
    private Long createNodeId;

    @Schema(description = "券创建方")
    private String createNodeName;

    @Schema(description = "券码有效期")
    private String indateDesc;

    @Schema(description = "券可核销方")
    private List<CardVoucherRuleOrgDTO> orgVerifyList;

    @Schema(description = "总库存")
    private int storeCount;

    @Schema(description = "可用库存")
    private int storeOverCount;

    @Schema(description = "最后修改时间")
    private LocalDateTime updateTime;
}
