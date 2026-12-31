package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取可以显示在前台的卡券模板集合【C端接口】
 */
@Data
public class GetCouponRuleList_LappParam {

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("userID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 券投放ID集合(用逗号隔开)
     */
    @JsonProperty("idList")
    @Schema(description = "券投放ID集合(用逗号隔开)")
    private List<Long> idList;
}
