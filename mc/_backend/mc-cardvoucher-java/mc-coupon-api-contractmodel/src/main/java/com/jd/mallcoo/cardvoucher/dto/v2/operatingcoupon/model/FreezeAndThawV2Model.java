package com.jd.mallcoo.cardvoucher.dto.v2.operatingcoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v2.operatingcoupon.entity.FreezeAndThawV2Out;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券 冻结/解冻 V2 返回Model
 */
@Data
public class FreezeAndThawV2Model {

    /**
     * 是否成功（注：若不用知道每张券的操作状态，则直接用此列判断操作结果即可）
     */
    @JsonProperty("IsSuccess")
    @Schema(description = "是否成功（注：若不用知道每张券的操作状态，则直接用此列判断操作结果即可）")
    private Boolean isSuccess;

    /**
     * 每张券的操作结果
     */
    @JsonProperty("FreezeAndThawV2List")
    @Schema(description = "每张券的操作结果")
    private List<FreezeAndThawV2Out> freezeAndThawV2List;
}
