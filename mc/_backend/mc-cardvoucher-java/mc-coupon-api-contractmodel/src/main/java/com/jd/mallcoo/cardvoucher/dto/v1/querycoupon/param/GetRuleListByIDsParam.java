package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 根据ID列表查询规则参数
 */
@Data
@Schema(description = "根据ID列表查询规则参数")
public class GetRuleListByIDsParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     * @deprecated 已废弃，方法逻辑中未使用此字段
     */
    @Deprecated
    @Schema(description = "商场ID（已废弃，方法逻辑中未使用此字段）")
    private Long mallID;

    @Schema(description = "规则ID列表")
    private List<Long> ruleIDs;

    @Schema(description = "创建方节点ID，有值时匹配 CardVoucherRuleV2.CreateNodeID")
    private Long createNodeID;

    @Schema(description = "可发放方节点ID列表，有值时匹配 CardVoucherRuleOrg 可发放方(OrgType=1)")
    private List<Long> sendNodeIDList;

    @Schema(description = "可核销方节点ID列表，有值时匹配 CardVoucherRuleOrg 可核销方(OrgType=2, 当前VrID)")
    private List<Long> useNodeIDList;
}
