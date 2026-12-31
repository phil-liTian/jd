package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.common.RequestModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

/**
 * 获取投放的券模板基本信息列表 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetRuleByPutIDsRequest extends RequestModel {

    /**
     * 组织架构节点ID
     */
    @JsonProperty("NodeID")
    @Schema(description = "组织架构节点ID")
    private long nodeID;

    /**
     * 券模板ID集合（原投放ID已废弃，实际传入券模板ID（CVRID）的值）【必填】
     */
    @JsonProperty("PICMIDList")
    @Schema(description = "券模板ID集合（原投放ID已废弃，实际传入券模板ID（CVRID）的值）【必填】")
    private List<Long> picmidList;

    /**
     * 用户ID【选填，传入要领券的用户ID，接口会返回该用户在相关限制下的已领取数量】
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID【选填，传入要领券的用户ID，接口会返回该用户在相关限制下的已领取数量】")
    private long userID;
}
