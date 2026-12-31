package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 查询券模板 实体
 */
@Data
@Schema(description = "查询券模板 实体")
public class GetRules_Out implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券模板ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券模板ID")
    private Long id;

    /**
     * 商场ID
     */
    @Deprecated
    @JsonProperty("MallID")
    @Schema(description = "商场ID（已废弃）")
    private Long mallID;

    @Schema(description = "券平台类型")
    @JsonProperty("PlatformName")
    private String platformName;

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
     * <p>枚举值: 1-代金券, 2-折扣券, 3-兑换券, 4-优惠券, 5-停车券, 6-团购券, 7-入场券</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    @JsonProperty("TypeName")
    @Schema(description = "券类型描述")
    private String typeName;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private BigDecimal singleCosts;

    /**
     * 单张补贴【元】
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴【元】")
    private BigDecimal subsidy;

    /**
     * 减免金额【代金券专用】
     */
    @JsonProperty("ReduceMoney")
    @Schema(description = "减免金额【代金券专用】")
    private BigDecimal reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    private BigDecimal deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @JsonProperty("DiscountAmount")
    @Schema(description = "折扣额度【折扣券专用】")
    private BigDecimal discountAmount;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @Deprecated
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）（已废弃）")
    private Integer verification;

    /**
     * 有效期（拼接后的描述）【需要券模块自己拼接好返回】
     */
    @JsonProperty("YXQ")
    @Schema(description = "有效期（拼接后的描述）【需要券模块自己拼接好返回】")
    private String yxq;

    /**
     * 优惠内容
     */
    @JsonProperty("Desc")
    @Schema(description = "优惠内容")
    private String desc;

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
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 是否开启口令核销
     */
    @Deprecated
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令核销（已废弃）")
    private Boolean isPwdForVerify;

    /**
     * 商场或商家名称
     */
    @Deprecated
    @JsonProperty("MallOrShopName")
    @Schema(description = "商场或商家名称（已废弃）")
    private String mallOrShopName;

    /**
     * 参与商场集合（核销商场）
     */
    @Deprecated
    @JsonProperty("JoinMallList")
    @Schema(description = "参与商场集合（核销商场）（已废弃，改用NodeList）")
    private List<JoinMall> joinMallList;

    /**
     * 参与商家集合（核销商户）
     */
    @Deprecated
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）（已废弃，改用NodeList）")
    private List<JoinShop> joinShopList;

    /**
     * 券模板有效期类别
     * <p>枚举类型: IndateType</p>
     */
    @JsonProperty("IndateType")
    @Schema(description = "券模板有效期类别")
    private Integer indateType;

    /**
     * 券模板有效期开始时间【仅当 IndateType = 2 时有值】
     */
    @JsonProperty("FixedDateBegin")
    @Schema(description = "券模板有效期开始时间【仅当 IndateType = 2 时有值】")
    private LocalDateTime fixedDateBegin;

    /**
     * 券模板有效期结束时间【仅当 IndateType = 2 时有值】
     */
    @JsonProperty("FixedDateEnd")
    @Schema(description = "券模板有效期结束时间【仅当 IndateType = 2 时有值】")
    private LocalDateTime fixedDateEnd;

    /**
     * 抵用金额(元)【停车券专用】
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)【停车券专用】")
    private BigDecimal insteadMoney;

    /**
     * 抵消时常(分钟)【停车券专用】
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)【停车券专用】")
    private Long insteadTime;

    /**
     * 最后修改人名称
     */
    @JsonProperty("UpdateName")
    @Schema(description = "最后修改人名称")
    private String updateName;

    /**
     * 最后修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后修改时间")
    private LocalDateTime updateTime;

    /**
     * 集团ID【集团券有值】
     */
    @Deprecated
    @JsonProperty("GroupID")
    @Schema(description = "集团ID【集团券有值】（已废弃）")
    private Long groupID;

    /**
     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
     */
    @Deprecated
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID【仅集团券模板分配到商场去的此列有值】（已废弃）")
    private Long groupRuleID;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     */
    @Deprecated
    @JsonProperty("GroupRuleNo")
    @Schema(description = "集团券模板编号【仅集团券模板分配到商场去的此列有值】（已废弃）")
    private String groupRuleNo;

    /**
     * 券所属层级
     * <p>枚举类型: LevelType</p>
     */
    @Deprecated
    @JsonProperty("LevelType")
    @Schema(description = "券所属层级（已废弃）")
    private Integer levelType;

    /**
     * 券层级创建类别
     * <p>枚举类型: CreateLevelType</p>
     */
    @Deprecated
    @JsonProperty("CreateLevelType")
    @Schema(description = "券层级创建类别（已废弃）")
    private Integer createLevelType;

    /**
     * 商户ID（商户券有值）
     */
    @Deprecated
    @JsonProperty("ShopID")
    @Schema(description = "商户ID（商户券有值）（已废弃）")
    private Long shopID;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    // region 创建方节点信息

    /**
     * 创建方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @JsonProperty("CreateNodeType")
    @Schema(description = "创建方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）")
    private Integer createNodeType;

    /**
     * 创建方节点ID
     */
    @JsonProperty("CreateNodeID")
    @Schema(description = "创建方节点ID")
    private Long createNodeId;

    /**
     * 创建方节点名
     */
    @JsonProperty("CreateNodeName")
    @Schema(description = "创建方节点名")
    private String createNodeName;

    // endregion

    // region 券适用业务

    /**
     * 是否全部业务都支持发放（true：全部业务都支持发放）
     */
    @JsonProperty("IsAllSendChannel")
    @Schema(description = "是否全部业务都支持发放（true：全部业务都支持发放）")
    private Boolean isAllSendChannel;

    /**
     * 支持发放的业务渠道集合 CouponChangeChannelV2
     */
    @JsonProperty("SendChannelList")
    @Schema(description = "支持发放的业务渠道集合 CouponChangeChannelV2")
    private List<Integer> sendChannelList;

    /**
     * 可核销业务渠道集合 CouponChangeChannelV2
     */
    @JsonProperty("UseChannelList")
    @Schema(description = "可核销业务渠道集合 CouponChangeChannelV2")
    private List<Integer> useChannelList;

    // endregion

    // region 组织架构节点

    /**
     * 可发放方组织架构节点集合
     */
    @JsonProperty("SendNodeList")
    @Schema(description = "可发放方组织架构节点集合")
    private List<CardVoucherRuleOrgDTO> sendNodeList;

    /**
     * 可核销方组织架构节点集合
     */
    @JsonProperty("UseNodeList")
    @Schema(description = "可核销方组织架构节点集合")
    private List<CardVoucherRuleOrgDTO> useNodeList;

    // endregion
}
