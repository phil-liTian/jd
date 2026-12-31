package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetRules_Out;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 获取可用券模板【对应到CouponCenter.Service中的InnerGetRulesModel出参】
 */
@Data
@Schema(description = "获取可用券模板")
public class GetRulesModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券信息集合
     */
    @JsonProperty("GetRulesList")
    @Schema(description = "券信息集合")
    private List<GetRules_Out> getRulesList;

    /**
     * 数据总数量
     */
    @JsonProperty("Count")
    @Schema(description = "数据总数量")
    private Long count;

    public GetRulesModel() {
        this.getRulesList = new ArrayList<>();
    }
}
