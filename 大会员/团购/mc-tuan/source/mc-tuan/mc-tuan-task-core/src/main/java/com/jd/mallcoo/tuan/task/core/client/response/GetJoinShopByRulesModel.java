package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.task.core.client.dto.JoinMall;
import com.jd.mallcoo.tuan.task.core.client.dto.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取一批指定券模板对应的适用商户 回参Model
 */
@Data
public class GetJoinShopByRulesModel {

    /**
     * 券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "券模板编号")
    private String ruleNo;

    /**
     * 券模板ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "券模板ID")
    private Long ruleID;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 参与商场集合（核销商场）
     */
    @JsonProperty("JoinMallList")
    @Schema(description = "参与商场集合（核销商场）")
    private List<JoinMall> joinMallList;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShop> joinShopList;
}
