package com.jd.mallcoo.cardvoucher.contract.dto.mp.use;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 后台券核销返回Model
 */
@Data
@Schema(description = "后台券核销返回Model")
public class VerificationModel {

    /**
     * 券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "券模板编号")
    private String ruleNo;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 券类型描述
     */
    @JsonProperty("TypeDesc")
    @Schema(description = "券类型描述")
    private String typeDesc;

    /**
     * 券简介
     */
    @JsonProperty("Desc")
    @Schema(description = "券简介")
    private String desc;

    /**
     * 核销的券信息集合
     */
    @JsonProperty("CouponList")
    @Schema(description = "核销的券信息集合")
    private List<VerifiCouponModel> couponList;
}
