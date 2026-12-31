package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 后台发券详情-券项（V2）
 */
@Data
@Schema(description = "后台发券详情券项")
public class MPPutInCouponV2DetailCouponDTO {

    @Schema(description = "券模板ID")
    private Long ruleId;

    @Schema(description = "券类型")
    private Integer type;

    @Schema(description = "券类型名称")
    private String typeName;

    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "总库存")
    private Integer storeCount;

    @Schema(description = "可用库存")
    private Integer storeOverCount;

    @Schema(description = "本次投放量")
    private Integer issueCount;

    @Schema(description = "每人领取量")
    private Integer perUserLimit;

    @Schema(description = "券可核销方")
    private List<CardVoucherRuleOrgDTO> orgVerifyList = new ArrayList<>();
}
