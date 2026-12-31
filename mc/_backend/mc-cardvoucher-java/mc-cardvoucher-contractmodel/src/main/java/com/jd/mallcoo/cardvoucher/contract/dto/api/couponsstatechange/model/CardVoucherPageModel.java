package com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.contract.dto.history.GraphicDesc;
import com.jd.mallcoo.cardvoucher.contract.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.contract.entity.Entrance;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinMall;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalTime;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 卡券列表的Model
 */
@Data
@Schema(description = "卡券列表的Model")
public class CardVoucherPageModel {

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
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 类别描述
     */
    @JsonProperty("TypeDesc")
    @Schema(description = "类别描述")
    private String typeDesc;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private BigDecimal singleCosts;

    /**
     * 卡券颜色
     */
    @JsonProperty("Color")
    @Schema(description = "卡券颜色")
    private String color;

    /**
     * 减免金额【代金券专用】[元]
     */
    @JsonProperty("ReduceMoney")
    @Schema(description = "减免金额【代金券专用】[元]")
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
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    /**
     * 封面图片
     */
    @JsonProperty("CoverImage")
    @Schema(description = "封面图片")
    private String coverImage;

    /**
     * 图文介绍
     */
    @JsonProperty("GraphicDescList")
    @Schema(description = "图文介绍")
    private List<GraphicDesc> graphicDescList;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 商务服务集合
     */
    @JsonProperty("BusineServiceList")
    @Schema(description = "商务服务集合")
    private List<Long> busineServiceList;

    /**
     * 入口集合
     */
    @JsonProperty("EntranceList")
    @Schema(description = "入口集合")
    private List<Entrance> entranceList;

    /**
     * 有效期类别
     *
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
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    @Schema(description = "固定日期[结束]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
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
     *
     * <p>枚举类型: DateCycleType</p>
     */
    @JsonProperty("DateCycleType")
    @Schema(description = "相对有效期周期类别")
    private Integer dateCycleType;

    /**
     * 有效期描述
     */
    @JsonProperty("IndateDesc")
    @Schema(description = "有效期描述")
    private String indateDesc;

    /**
     * 是否为全部时段可用【废弃】
     */
    @JsonProperty("IsAllTime")
    @Schema(description = "是否为全部时段可用【废弃】")
    @Deprecated
    private Boolean isAllTime;


    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)")
    private List<Integer> partTimeList;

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
     * 用户是否可以分享领券链接
     */
    @JsonProperty("IsShareLQLink")
    @Schema(description = "用户是否可以分享领券链接")
    private Boolean isShareLQLink;

    /**
     * 用户领券后是否可以转赠其他好友
     */
    @JsonProperty("IsDonationUser")
    @Schema(description = "用户领券后是否可以转赠其他好友")
    private Boolean isDonationUser;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     *
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 参与商场集合（核销商场）
     */
    @JsonProperty("JoinMallList")
    @Schema(description = "参与商场集合（核销商场）")
    private List<JoinMall> joinMallList;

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
     * 操作提示
     */
    @JsonProperty("OperationTips")
    @Schema(description = "操作提示")
    private String operationTips;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 抵用金额(元)【停车券专用】
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)【停车券专用】")
    private BigDecimal insteadMoney;

    /**
     * 抵消时长(分钟)【停车券专用】
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时长(分钟)【停车券专用】")
    private Long insteadTime;

    /**
     * 适用时段[开始](选择了抵扣停车时长才有这个选项)【废弃】
     */
    @JsonProperty("TimeBegin")
    @Schema(description = "适用时段[开始](选择了抵扣停车时长才有这个选项)【废弃】")
    @Deprecated
    private LocalTime timeBegin;


    /**
     * 适用时段[结束](选择了抵扣停车时长才有这个选项)【废弃】
     */
    @JsonProperty("TimeEnd")
    @Schema(description = "适用时段[结束](选择了抵扣停车时长才有这个选项)【废弃】")
    @Deprecated
    private LocalTime timeEnd;


    /**
     * 创建人ID
     */
    @JsonProperty("CreateID")
    @Schema(description = "创建人ID")
    private Long createID;

    /**
     * 创建人名称
     */
    @JsonProperty("CreateName")
    @Schema(description = "创建人名称")
    private String createName;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @JsonProperty("UpdateID")
    @Schema(description = "最后修改人ID")
    private Long updateID;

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
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime updateTime;

    /**
     * 状态
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private Integer state;

    /**
     * 微信审核状态
     *
     * <p>枚举类型: CheckState</p>
     */
    @JsonProperty("WXCheckState")
    @Schema(description = "微信审核状态")
    private Integer wxCheckState;

    /**
     * 微信减少库存失败数量
     */
    @JsonProperty("WXDeleteErrorCount")
    @Schema(description = "微信减少库存失败数量")
    private Integer wxDeleteErrorCount;

    /**
     * 兑换说明
     */
    @JsonProperty("ExchangeInfo")
    @Schema(description = "兑换说明")
    private String exchangeInfo;

    /**
     * 优惠说明
     */
    @JsonProperty("YouHuiInfo")
    @Schema(description = "优惠说明")
    private String youHuiInfo;

    /**
     * 微信card_id
     */
    @JsonProperty("WXCardID")
    @Schema(description = "微信card_id")
    private String wxCardID;

    /**
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴")
    private BigDecimal subsidy;

    /**
     * 展示类型
     *
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "展示类型")
    private Integer showType;

    /**
     * 每日可用时段
     */
    @JsonProperty("DPTList")
    @Schema(description = "每日可用时段")
    private List<DailyPartTime> dptList;

    /**
     * 是否投放
     */
    @JsonProperty("IsPutIn")
    @Schema(description = "是否投放")
    private Boolean isPutIn;

    /**
     * 是否进行过分配（集团券有值）
     */
    @JsonProperty("IsDistrib")
    @Schema(description = "是否进行过分配（集团券有值）")
    private Boolean isDistrib;

    /**
     * 是否进行过券码导出（商场券有值）
     */
    @JsonProperty("IsCodePutIn")
    @Schema(description = "是否进行过券码导出（商场券有值）")
    private Boolean isCodePutIn;

    /**
     * 券码导出数量（商场券有值）
     */
    @JsonProperty("CodePutInCount")
    @Schema(description = "券码导出数量（商场券有值）")
    private Integer codePutInCount;

    /**
     * 是否配置过领取码（商场券有值）
     */
    @JsonProperty("IsGetCode")
    @Schema(description = "是否配置过领取码（商场券有值）")
    private Boolean isGetCode;

    /**
     * 当前是否为受赠券（商户赠与商场的券有值）
     */
    @JsonProperty("AreBestowal")
    @Schema(description = "当前是否为受赠券（商户赠与商场的券有值）")
    private Boolean areBestowal;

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
     * 商户ID【商家券有值】
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID【商家券有值】")
    private Long shopID;

    /**
     * 商户券模板ID【仅商户赠与商场的券模板此列有值】
     */
    @JsonProperty("ShopRuleID")
    @Schema(description = "商户券模板ID【仅商户赠与商场的券模板此列有值】")
    private Long shopRuleID;

    /**
     * 商户券模板编号【仅商户赠与商场的券模板此列有值】
     */
    @JsonProperty("ShopRuleNo")
    @Schema(description = "商户券模板编号【仅商户赠与商场的券模板此列有值】")
    private String shopRuleNo;

    /**
     * 是否支持转赠（true：支持，false：不支持）
     */
    @JsonProperty("IsDonation")
    @Schema(description = "是否支持转赠（true：支持，false：不支持）")
    private Boolean isDonation;

    /**
     * 券所属层级
     *
     * <p>枚举类型: LevelType</p>
     */
    @JsonProperty("LevelType")
    @Schema(description = "券所属层级")
    private Integer levelType;

    /**
     * 券层级创建类别
     *
     * <p>枚举类型: CreateLevelType</p>
     */
    @JsonProperty("CreateLevelType")
    @Schema(description = "券层级创建类别")
    private Integer createLevelType;

    /**
     * 券激活状态
     *
     * <p>枚举类型: ActiveStatus</p>
     */
    @JsonProperty("ActiveStatus")
    @Schema(description = "券激活状态")
    private Integer activeStatus;

    /**
     * 券激活状态描述
     */
    @JsonProperty("ActiveStatusDesc")
    @Schema(description = "券激活状态描述")
    private String activeStatusDesc;

    /**
     * 默认构造函数
     */
    public CardVoucherPageModel() {
        graphicDescList = new ArrayList<>();
        busineServiceList = new ArrayList<>();
        entranceList = new ArrayList<>();
        partTimeList = new ArrayList<>();
        joinShopList = new ArrayList<>();
        dptList = new ArrayList<>();
    }
}
