package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券模板投放信息
 */
@Data
@Schema(description = "券模板投放信息")
public class GetMPPutInCouponRuleModel_PutInCouponInfo {

    /**
     * 券类型名称
     */
    @Schema(description = "券类型名称")
    private String typeName;

    /**
     * 卡券模板编号
     */
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 券名称
     */
    @Schema(description = "券名称")
    private String name;

    /**
     * 每人最多领取数量
     */
    @Schema(description = "每人最多领取数量")
    private Integer epMaxGet;

    /**
     * 库存总数(大于等于0)
     */
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @Schema(description = "剩余库存")
    private Integer storeOverCount;

    /**
     * 投放库存
     */
    @Schema(description = "投放库存")
    private Integer putInStoreCount;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @Schema(description = "是否开启口令验证[如果启用了微信券体系，没有此选项]")
    private Boolean isPwdForVerify;

    /**
     * 投放ID
     */
    @Schema(description = "投放ID")
    private Long picmid;

    /**
     * 券模板ID
     */
    @Schema(description = "券模板ID")
    private Long cvrid;


    @Schema(description = "券可核销方")
    private List<CardVoucherRuleOrgDTO> orgVerifyList;

}
