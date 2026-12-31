package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 查询卡券投放情况的出参
 */
@Data
public class PutInCouponManageModel {

    /**
     * 编号
     */
    @JsonProperty("ID")
    @Schema(description = "编号")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商场名
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名")
    private String mallName;

    /**
     * 集团ID【集团券投放有值】
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID【集团券投放有值】")
    private Long groupID;

    /**
     * 商户券投放有值
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户券投放有值")
    private Long shopID;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 卡券名称
     */
    @JsonProperty("RuleName")
    @Schema(description = "卡券名称")
    private String ruleName;

    /**
     * 集团券模板编号
     */
    @JsonProperty("GroupRuleNo")
    @Schema(description = "集团券模板编号")
    private String groupRuleNo;

    /**
     * 商户券模板编号
     */
    @JsonProperty("ShopRuleNo")
    @Schema(description = "商户券模板编号")
    private String shopRuleNo;

    /**
     * 卡券类型
     */
    @JsonProperty("CardVoucherTypeName")
    @Schema(description = "卡券类型")
    private String cardVoucherTypeName;

    /**
     * 使用有效期
     */
    @JsonProperty("UseSpanDsc")
    @Schema(description = "使用有效期")
    private String useSpanDsc;

    /**
     * 投放渠道ID
     */
    @JsonProperty("PutInChannelID")
    @Schema(description = "投放渠道ID")
    private Long putInChannelID;

    /**
     * 投放渠道
     */
    @JsonProperty("PutInChannelName")
    @Schema(description = "投放渠道")
    private String putInChannelName;

    /**
     * 第三方ID
     */
    @JsonProperty("ThirdPartyID")
    @Schema(description = "第三方ID")
    private String thirdPartyID;

    /**
     * 第三方名称
     */
    @JsonProperty("ThirdPartyName")
    @Schema(description = "第三方名称")
    private String thirdPartyName;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverCount")
    @Schema(description = "剩余库存")
    private Integer storeOverCount;

    /**
     * 渠道库存总数(大于等于0)
     */
    @JsonProperty("ChannelStoreCount")
    @Schema(description = "渠道库存总数(大于等于0)")
    private Integer channelStoreCount;

    /**
     * 渠道剩余库存
     */
    @JsonProperty("ChannelStoreOverCount")
    @Schema(description = "渠道剩余库存")
    private Integer channelStoreOverCount;

    /**
     * 是否已经停止使用
     */
    @JsonProperty("IsUseSpanEnd")
    @Schema(description = "是否已经停止使用")
    private Boolean isUseSpanEnd;

    /**
     * 得到最后修改的时间和修改人的描述
     */
    @JsonProperty("UserModifiedDesc")
    @Schema(description = "得到最后修改的时间和修改人的描述")
    private String userModifiedDesc;

    /**
     * 券所属层级【冗余券模板】
     * <p>枚举类型: LevelType</p>
     */
    @JsonProperty("LevelType")
    @Schema(description = "券所属层级【冗余券模板】")
    private Integer levelType;

    /**
     * 券所属层级描述【冗余券模板】
     */
    @JsonProperty("LevelTypeDesc")
    @Schema(description = "券所属层级描述【冗余券模板】")
    private String levelTypeDesc;

    /**
     * 券投放主体类型
     * <p>枚举类型: PutInLevelType</p>
     */
    @JsonProperty("PutInLevelType")
    @Schema(description = "券投放主体类型")
    private Integer putInLevelType;

    /**
     * 券投放主体类型
     */
    @JsonProperty("PutInLevelTypeDesc")
    @Schema(description = "券投放主体类型")
    private String putInLevelTypeDesc;

    /**
     * 券渠道（猫酷券、微信券、……）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券渠道（猫酷券、微信券、……）")
    private Integer platformType;

    /**
     * 券渠道描述
     */
    @JsonProperty("PlatformTypeDesc")
    @Schema(description = "券渠道描述")
    private String platformTypeDesc;
}
