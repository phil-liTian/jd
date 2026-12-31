package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 校验VCode出参
 */
@Data
@Schema(description = "校验VCode出参")
public class CheckVCodeModel implements Serializable {

    private static final long serialVersionUID = 1L;

    public CheckVCodeModel() {
        this.couponInfos = new java.util.ArrayList<>();
        this.shopInfo = new java.util.ArrayList<>();
        this.useNodeList = new java.util.ArrayList<>();
    }

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    @Schema(description = "券名称(标题)")
    private String name;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "券模板编号")
    private String ruleNo;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private boolean isThirdVCode;

    /**
     * 三方名
     */
    @JsonProperty("TprName")
    @Schema(description = "三方名")
    private String tprName;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）【已废弃】改用 NodeList
     *
     * <p>枚举类型: VerificationType</p>
     */
    @Deprecated
    @JsonProperty("Verification")
    @Schema(description = "【已废弃】核销方，改用 NodeList")
    private Integer verification;

    /**
     * 使用时段
     */
    @JsonProperty("UsePartTime")
    @Schema(description = "使用时段")
    private String usePartTime;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;

    /**
     * 可被使用的券信息
     */
    @JsonProperty("CouponInfos")
    @Schema(description = "可被使用的券信息")
    private List<com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCheckVCode> couponInfos;

    /**
     * 可使用店铺集合【已废弃】改用 NodeList
     */
    @Deprecated
    @JsonProperty("ShopInfo")
    @Schema(description = "【已废弃】可使用店铺集合，改用 NodeList")
    private List<com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.ShopInfo_CheckVCode> shopInfo;

    /**
     * 可核销方组织架构节点集合（券可核销方与入参 NodeIDList 的交集）
     */
    @JsonProperty("UseNodeList")
    @Schema(description = "可核销方组织架构节点集合（券可核销方与入参 NodeIDList 的交集）")
    private List<CardVoucherRuleOrgDTO> useNodeList;
}
