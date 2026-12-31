package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.util.List;

/**
 * 查询卡券投放情况的入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "查询卡券投放情况的入参")
public class PutInCouponManageParam extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private long groupID;

    /**
     * 商户ID【商户券有值】
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID【商户券有值】")
    private long shopID;

    /**
     * 券模板ID【券渠道自己的模板ID】
     */
    @JsonProperty("RuleID")
    @Schema(description = "券模板ID【券渠道自己的模板ID】")
    private long ruleID;

    /**
     * 券模板ID【券中心的模板ID】
     */
    @JsonProperty("CCRuleID")
    @Schema(description = "券模板ID【券中心的模板ID】")
    private long ccRuleID;

    /**
     * 集团券模板ID【券中心的模板ID】
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID【券中心的模板ID】")
    private long groupRuleID;

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    @Schema(description = "券名称(标题)")
    private String name;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private int type;

    /**
     * 投放渠道ID
     */
    @JsonProperty("PutInChannelID")
    @Schema(description = "投放渠道ID")
    private int putInChannelID;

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
     * 券平台类别
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别")
    private int platformType;

    /**
     * 券投放商场ID集合
     */
    @JsonProperty("PICMMallIDList")
    @Schema(description = "券投放商场ID集合")
    private List<Long> picmMallIDList;

    /**
     * 券投放主体类型
     * <p>枚举类型: PutInLevelType</p>
     */
    @JsonProperty("PutInLevelType")
    @Schema(description = "券投放主体类型")
    private int putInLevelType;

    /**
     * 当前后台层级
     * <p>枚举类型: MPLevelType</p>
     */
    @JsonProperty("MPLevelType")
    @Schema(description = "当前后台层级")
    private int mpLevelType;

    /**
     * 所属方类别（查询用）
     * <p>枚举类型: BlevelType</p>
     */
    @JsonProperty("BlevelType")
    @Schema(description = "所属方类别（查询用）")
    private int blevelType;

    /**
     * 当前页码
     */
    @JsonProperty("PageIndex")
    @Schema(description = "当前页码")
    private int pageIndex;

    /**
     * 显示条数
     */
    @JsonProperty("PageSize")
    @Schema(description = "显示条数")
    private int pageSize;
}
