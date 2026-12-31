package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

/**
 * 获取投放的券规则基本信息列表 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetRuleByPutIDsParam extends LappBaseParam {

    /**
     * 投放ID集合【必填】
     */
    @JsonProperty("PICMIDList")
    @Schema(description = "投放ID集合【必填】")
    private List<Long> picmidList;
}
