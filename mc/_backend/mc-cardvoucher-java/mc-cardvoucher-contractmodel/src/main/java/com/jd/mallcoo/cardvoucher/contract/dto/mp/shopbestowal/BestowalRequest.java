package com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.ArrayList;
import java.util.List;

/**
 * 确认赠与（支持批量赠与） 接口入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class BestowalRequest extends BaseParam {

    /**
     * 商户ID【必填】
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID【必填】")
    private Long shopID;

    /**
     * 赠与明细【必填】
     */
    @JsonProperty("Details")
    @Schema(description = "赠与明细【必填】")
    private List<BestowalDetailModel> details;

    public BestowalRequest() {
        this.details = new ArrayList<>();
    }
}
