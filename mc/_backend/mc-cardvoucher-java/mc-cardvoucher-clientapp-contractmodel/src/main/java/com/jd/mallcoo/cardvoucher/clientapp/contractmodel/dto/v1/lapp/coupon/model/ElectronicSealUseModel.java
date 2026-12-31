package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.ElectronicSealUse;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 电子印章核销 出参
 */
@Data
public class ElectronicSealUseModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private long mallID;

    /**
     * 核销详情集合
     */
    @JsonProperty("UseInfoList")
    @Schema(description = "核销详情集合")
    private List<ElectronicSealUse> useInfoList;
}
