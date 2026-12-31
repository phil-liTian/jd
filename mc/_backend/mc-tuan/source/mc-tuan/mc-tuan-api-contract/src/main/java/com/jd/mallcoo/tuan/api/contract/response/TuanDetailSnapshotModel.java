package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.TuanDetailDto;
import com.jd.mallcoo.tuan.api.contract.dto.TuanGoodsDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class TuanDetailSnapshotModel {
    @Schema(description = "团购")
    @JsonProperty("Tuan")
    private TuanDetailDto tuan;

    @Schema(description = "商品集合")
    @JsonProperty("TuanGoods")
    private List<TuanGoodsDto> tuanGoods;

    @Schema(description = "使用新支付流程")
    @JsonProperty("NewPay")
    private boolean newPay;
}
