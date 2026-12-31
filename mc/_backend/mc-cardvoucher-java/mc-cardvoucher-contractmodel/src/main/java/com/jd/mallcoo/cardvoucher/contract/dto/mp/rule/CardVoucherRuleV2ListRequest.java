package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.BasePageListParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;

/**
 * 券模板列表查询请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券模板列表查询请求")
public class CardVoucherRuleV2ListRequest extends BasePageListParam {

    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "券类型")
    private Integer type;

    @Schema(description = "券模板状态")
    private Integer ruleStatus;

    @Schema(description = "是否存在草稿")
    private Boolean hasDraft;

    @Schema(description = "券审批状态")
    private Integer auditStatus;

    @Schema(description = "券码来源（是否第三方券码）")
    private Boolean isThirdVCode;

    @Schema(description = "转赠功能状态")
    private Boolean isDonation;

    @Schema(description = "创建主体类型")
    private Integer createNodeType;

    @Schema(description = "创建主体")
    private Long createNodeId;

    @Schema(description = "券可发放方（按组织节点ID筛选）")
    private Long orgSendNodeId;

    @Schema(description = "券可核销方（按组织节点ID筛选）")
    private Long orgVerifyNodeId;

    @Schema(description = "三方名称")
    private String tprName;

    @Schema(description = "创建时间-开始")
    private LocalDateTime createTimeBegin;

    @Schema(description = "创建时间-结束")
    private LocalDateTime createTimeEnd;

    @Schema(description = "最后修改时间-开始")
    private LocalDateTime updateTimeBegin;

    @Schema(description = "最后修改时间-结束")
    private LocalDateTime updateTimeEnd;

    @Schema(description = "是否有可用库存")
    private Boolean isStock;
}