package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取一批指定券模板对应的适用商户 接口入参
 */
@Data
public class GetJoinShopByRulesRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;
    /**
     * 券模板编号集合【三选一】
     */
    @Schema(description = "券模板编号集合【三选一】")
    @JsonProperty("RuleNoList")
    private List<String> ruleNoList;
    /**
     * 券模板ID集合【三选一】
     */
    @Schema(description = "券模板ID集合【三选一】")
    @JsonProperty("RuleIDList")
    private List<Long> ruleIDList;
}
