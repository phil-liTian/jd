package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinMall;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalTime;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 查询券模板列表实体对象返回
 */
@Data
@Schema(description = "查询券模板列表实体对象返回")
public class CardVoucherRuleResponse implements Serializable {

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
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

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
     * 券平台类别（1：猫酷券）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别（1：猫酷券）")
    private Integer platformType;

    /**
     * 券平台名称
     */
    @JsonProperty("PlatformName")
    @Schema(description = "券平台名称")
    private String platformName;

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
     * 类型名称
     */
    @JsonProperty("TypeName")
    @Schema(description = "类型名称")
    private String typeName;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    @JsonProperty("VerificationDesc")
    @Schema(description = "核销方描述")
    private String verificationDesc;

    /**
     * 如果核销放是商家，此处存储商家ID集合
     */
    @JsonProperty("ShopIDList")
    @Schema(description = "如果核销放是商家，此处存储商家ID集合")
    private List<Long> shopIDList;

    /**
     * 如果核销放是商家，此处存储商家名称集合
     */
    @JsonProperty("ShopNameList")
    @Schema(description = "如果核销放是商家，此处存储商家名称集合")
    private String shopNameList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证[如果启用了微信券体系，没有此选项]")
    private Boolean isPwdForVerify;

    /**
     * 封面图片
     */
    @JsonProperty("CoverImage")
    @Schema(description = "封面图片")
    private String coverImage;

    /**
     * 有效期（拼接后的描述）
     */
    @JsonProperty("YXQ")
    @Schema(description = "有效期（拼接后的描述）")
    private String yxq;

    /**
     * 优惠内容
     */
    @JsonProperty("Desc")
    @Schema(description = "优惠内容")
    private String desc;

    /**
     * 有效期类别
     * <p>枚举类型: IndateType</p>
     */
    @JsonProperty("IndateType")
    @Schema(description = "有效期类别")
    private Integer indateType;

    /**
     * 固定日期[开始]
     */
    @JsonProperty("FixedDateBegin")
    @Schema(description = "固定日期[开始]")
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    @Schema(description = "固定日期[结束]")
    private LocalDateTime fixedDateEnd;

    /**
     * 延后生效天数
     */
    @JsonProperty("DelayEffectiveDays")
    @Schema(description = "延后生效天数")
    private Integer delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @JsonProperty("DelayEffectiveTime")
    @Schema(description = "延后生效天数的时分秒")
    private LocalTime delayEffectiveTime;

    /**
     * 有效天数
     */
    @JsonProperty("EffectiveDays")
    @Schema(description = "有效天数")
    private Integer effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @JsonProperty("EffectiveTime")
    @Schema(description = "有效天数的时分秒")
    private LocalTime effectiveTime;

    /**
     * 相对有效期周期类别
     * <p>枚举类型: DateCycleType</p>
     */
    @JsonProperty("DateCycleType")
    @Schema(description = "相对有效期周期类别")
    private Integer dateCycleType;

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
     * 微信审核状态
     * <p>枚举类型: CheckState</p>
     */
    @JsonProperty("WXCheckState")
    @Schema(description = "微信审核状态")
    private Integer wxCheckState;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 微信审核状态名称
     */
    @JsonProperty("StatuName")
    @Schema(description = "微信审核状态名称")
    private String statuName;

    /**
     * 商场或商家名称
     */
    @JsonProperty("MallOrShopName")
    @Schema(description = "商场或商家名称")
    private String mallOrShopName;

    /**
     * 适用商场
     */
    @JsonProperty("JoinMallList")
    @Schema(description = "适用商场")
    private List<JoinMall> joinMallList;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShop> joinShopList;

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
    @JsonProperty("GroupID")
    @Schema(description = "集团ID【集团券有值】")
    private Long groupID;

    /**
     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID【仅集团券模板分配到商场去的此列有值】")
    private Long groupRuleID;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     */
    @JsonProperty("GroupRuleNo")
    @Schema(description = "集团券模板编号【仅集团券模板分配到商场去的此列有值】")
    private String groupRuleNo;

    /**
     * 券所属层级
     * <p>枚举类型: LevelType</p>
     */
    @JsonProperty("LevelType")
    @Schema(description = "券所属层级")
    private Integer levelType;

    @JsonProperty("LevelTypeDesc")
    @Schema(description = "券层级描述")
    private String levelTypeDesc;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    private BigDecimal deductible;
}
