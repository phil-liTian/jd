package com.jd.mallcoo.cardvoucher.contract.dto.mp.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 选择券信息
 */
@Data
@Schema(description = "选择券信息")
public class OptCoupon {

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 卡券模板编号
     */
    @JsonProperty("CardVoucherRuleNO")
    @Schema(description = "卡券模板编号")
    private String cardVoucherRuleNO;

    /**
     * 卡券模板名称
     */
    @JsonProperty("CardVoucherRuleName")
    @Schema(description = "卡券模板名称")
    private String cardVoucherRuleName;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    @Schema(description = "每人最多领取数量（输入数字正整数）")
    private Integer epMaxGet;

    /**
     * 每人每天最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPEDMaxGet")
    @Schema(description = "每人每天最多领取数量（输入数字正整数）")
    private Integer epedMaxGet;

    /**
     * 初始投放量
     */
    @JsonProperty("StoreCount")
    @Schema(description = "初始投放量")
    private Integer storeCount;
}
