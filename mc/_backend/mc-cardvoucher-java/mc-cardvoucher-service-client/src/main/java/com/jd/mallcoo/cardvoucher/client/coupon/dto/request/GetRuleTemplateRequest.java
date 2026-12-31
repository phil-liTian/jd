package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import com.jd.mallcoo.cardvoucher.common.RequestModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取券模板展示模板数据 入参
 */
@Data
public class GetRuleTemplateRequest extends RequestModel {

    /**
     * 组织架构节点ID
     */
    @Schema(description = "组织架构节点ID")
    private long nodeID;

    /**
     * 券模板ID【与 PICMID 二选一】
     */
    @Schema(description = "券模板ID【与 PICMID 二选一】")
    private long ruleID;

    /**
     * 原投放ID已废弃，实际传入券模板ID（CVRID）的值【与 RuleID 二选一】
     */
    @Schema(description = "原投放ID已废弃，实际传入券模板ID（CVRID）的值【与 RuleID 二选一】")
    private long picmid;
}
