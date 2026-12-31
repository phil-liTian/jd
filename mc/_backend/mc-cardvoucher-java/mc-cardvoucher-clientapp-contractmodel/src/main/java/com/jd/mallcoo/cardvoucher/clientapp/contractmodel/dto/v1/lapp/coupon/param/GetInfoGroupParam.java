package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

/**
 * 根据发券订单/券码集合，获取对应的券信息整合 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetInfoGroupParam extends LappBaseParam {

    /**
     * 三级渠道ID/发券订单ID【必填】
     */
    @JsonProperty("BusinessIDList")
    @Schema(description = "三级渠道ID/发券订单ID【必填】")
    private List<String> businessIDList;

    /**
     * 卡券规则编号（填入则 根据"BusinessIDList"来做二次过滤）【选填】
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券规则编号（填入则 根据\"BusinessIDList\"来做二次过滤）【选填】")
    private String ruleNo;
}
