package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;


import com.jd.mallcoo.cardvoucher.common.RequestModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class GetInfoGroupRequest extends RequestModel {
    /**
     * 组织架构节点ID【必填】
     */
    @Schema(description = "组织架构节点ID【必填】")
    private long nodeID;

    /**
     * 用户ID【必填】
     */
    @Schema(description = "用户ID【必填】")
    private long userID;

    /**
     * 三级渠道ID/发券订单ID【必填】
     */
    @Schema(description = "三级渠道ID/发券订单ID【必填】")
    private List<String> businessIDList;

    /**
     * 卡券规则编号（填入则 根据"BusinessIDList"来做二次过滤）【选填】
     */
    @Schema(description = "卡券规则编号（填入则 根据\"BusinessIDList\"来做二次过滤）【选填】")
    private String ruleNo;
}
