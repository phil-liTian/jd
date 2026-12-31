package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券模板信息
 */
@Data
public class CouponRuleInfoModel {

    /**
     * 卡券模板ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券模板ID")
    private Long id;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    @Schema(description = "券名称(标题)")
    private String name;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 封面图片
     */
    @JsonProperty("CoverImage")
    @Schema(description = "封面图片")
    private String coverImage;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverGount")
    @Schema(description = "剩余库存")
    private Integer storeOverGount;

    /**
     * 投放库存总数(大于等于0)
     */
    @JsonProperty("PutInStoreCount")
    @Schema(description = "投放库存总数(大于等于0)")
    private Integer putInStoreCount;

    /**
     * 投放剩余库存
     */
    @JsonProperty("PutInStoreOverGount")
    @Schema(description = "投放剩余库存")
    private Integer putInStoreOverGount;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShop> joinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证[如果启用了微信券体系，没有此选项]")
    private Boolean isPwdForVerify;

    /**
     * 微信审核状态
     * <p>枚举类型: CheckState</p>
     */
    @JsonProperty("WXCheckState")
    @Schema(description = "微信审核状态")
    private Integer wxCheckState;

    /**
     * 投放ID
     */
    @JsonProperty("PutInID")
    @Schema(description = "投放ID")
    private Long putInID;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    @Schema(description = "每人最多领取数量（输入数字正整数）")
    private Integer epMaxGet;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EDMaxGet")
    @Schema(description = "每日最多领取数量（输入数字正整数）")
    private Integer edMaxGet;

    /**
     * 每日最多领取数量剩余（输入数字正整数）
     */
    @JsonProperty("EDMaxGetOverplus")
    @Schema(description = "每日最多领取数量剩余（输入数字正整数）")
    private Integer edMaxGetOverplus;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    @Schema(description = "是否开启每日无限领取")
    private Boolean isEDMaxGetInfinite;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    @Schema(description = "是否开启每人无限领取")
    private Boolean isEPMaxGetInfinite;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;
}
