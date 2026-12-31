package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinMall;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 获取指定券明细接口回参DTO
 */
@Data
@Schema(description = "获取指定券明细接口回参DTO")
public class CouponDetailModel {

    /**
     * 卡券ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券ID")
    private Long id;

    /**
     * 卡券模板ID（券中心的模板ID）
     */
    @JsonProperty("RuleID")
    @Schema(description = "卡券模板ID（券中心的模板ID）")
    private Long ruleID;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 撤销核销次数
     */
    @JsonProperty("CancelCount")
    @Schema(description = "撤销核销次数")
    private Long cancelCount;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    @Schema(description = "卡券名称")
    private String name;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 平台类型（领取平台）
     *
     * <p>枚举类型: CouponChangePlatformV2</p>
     */
    @JsonProperty("OPType")
    @Schema(description = "平台类型（领取平台）")
    private Integer opType;

    /**
     * 渠道ID【渠道分类】
     */
    @JsonProperty("PutInChannelID")
    @Schema(description = "渠道ID【渠道分类】")
    private Long putInChannelID;

    /**
     * 渠道编号
     */
    @JsonProperty("ChannelNo")
    @Schema(description = "渠道编号")
    private String channelNo;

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
     * 原始UID
     */
    @JsonProperty("OriginalUID")
    @Schema(description = "原始UID")
    private Long originalUID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 用户名
     */
    @JsonProperty("UserName")
    @Schema(description = "用户名")
    private String userName;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 会员号
     */
    @JsonProperty("CardNo")
    @Schema(description = "会员号")
    private String cardNo;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     *
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）
     *
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("VerificationSource")
    @Schema(description = "核销来源（1：猫管家 2：后台 3：口令核销 4：系统 6：开放平台）")
    private Integer verificationSource;

    /**
     * 核销来源描述
     */
    @JsonProperty("VerificationSourceDesc")
    @Schema(description = "核销来源描述")
    private String verificationSourceDesc;

    /**
     * 核销商户ID
     */
    @JsonProperty("OperatorShopID")
    @Schema(description = "核销商户ID")
    private Long operatorShopID;

    /**
     * 核销商户名称
     */
    @JsonProperty("OperatorShopName")
    @Schema(description = "核销商户名称")
    private String operatorShopName;

    /**
     * 核销商场ID
     */
    @JsonProperty("OperatorMallID")
    @Schema(description = "核销商场ID")
    private Long operatorMallID;

    /**
     * 核销商场名称
     */
    @JsonProperty("OperatorMallName")
    @Schema(description = "核销商场名称")
    private String operatorMallName;

    /**
     * 核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
     */
    @JsonProperty("OperatorID")
    @Schema(description = "核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】")
    private Long operatorID;

    /**
     * 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】")
    private String operatorName;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTime;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime overdueTime;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后修改时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime updateTime;

    /**
     * 领取状态
     *
     * <p>枚举类型: ReceiveState</p>
     */
    @JsonProperty("ReceiveState")
    @Schema(description = "领取状态")
    private Integer receiveState;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 状态
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private Integer state;

    /**
     * 领取时间
     */
    @JsonProperty("ReceiveTime")
    @Schema(description = "领取时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime receiveTime;

    /**
     * 投放ID
     */
    @JsonProperty("PutInCouponManageID")
    @Schema(description = "投放ID")
    private Long putInCouponManageID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @JsonProperty("TraceID")
    @Schema(description = "追踪ID【四级渠道ID】")
    private String traceID;

    /**
     * 批次编号
     */
    @JsonProperty("BatchNO")
    @Schema(description = "批次编号")
    private String batchNO;

    /**
     * 事务ID【三级渠道ID】
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID【三级渠道ID】")
    private String bussinessID;

    /**
     * 第三方ID【一级渠道ID】
     */
    @JsonProperty("ThirdPartyID")
    @Schema(description = "第三方ID【一级渠道ID】")
    private String thirdPartyID;

    /**
     * 第三方名称【一级渠道名称】
     */
    @JsonProperty("ThirdPartyName")
    @Schema(description = "第三方名称【一级渠道名称】")
    private String thirdPartyName;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    @JsonProperty("ThirdPartyItemID")
    @Schema(description = "第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】")
    private String thirdPartyItemID;

    /**
     * POS机ID【第三方核销的时候传入的】
     */
    @JsonProperty("POSID")
    @Schema(description = "POS机ID【第三方核销的时候传入的】")
    private String posid;

    /**
     * 流水号【第三方核销的时候传入的】
     */
    @JsonProperty("TradeSerialNo")
    @Schema(description = "流水号【第三方核销的时候传入的】")
    private String tradeSerialNo;

    /**
     * 订单编号【第三方核销的时候传入的】
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单编号【第三方核销的时候传入的】")
    private String orderNo;

    /**
     * 第三方核销人名称【第三方核销的时候传入的】
     */
    @JsonProperty("ThirdOperator")
    @Schema(description = "第三方核销人名称【第三方核销的时候传入的】")
    private String thirdOperator;

    /**
     * 场次信息【场次券专用】
     */
    @JsonProperty("EntranceVoucherInfo")
    @Schema(description = "场次信息【场次券专用】")
    private String entranceVoucherInfo;

    /**
     * 发券商户ID（没有为0）
     */
    @JsonProperty("SendShopID")
    @Schema(description = "发券商户ID（没有为0）")
    private Long sendShopID;

    /**
     * 发券方（没有为none）
     *
     * <p>枚举类型: OperationMethod</p>
     */
    @JsonProperty("SendType")
    @Schema(description = "发券方（没有为none）")
    private Integer sendType;

    /**
     * 券平台类别（1：猫酷券）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别（1：猫酷券）")
    private Integer platformType;

    /**
     * 核销方版本ID
     */
    @JsonProperty("VerifiRuleVersionID")
    @Schema(description = "核销方版本ID")
    private Long verifiRuleVersionID;

    /**
     * 集团ID【集团券有值】
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID【集团券有值】")
    private Long groupID;

    /**
     * 集团券模板ID【集团券有值】
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID【集团券有值】")
    private Long groupRuleID;

    /**
     * 券所属层级
     *
     * <p>枚举类型: LevelType</p>
     */
    @JsonProperty("LevelType")
    @Schema(description = "券所属层级")
    private Integer levelType;

    /**
     * 券层级创建类别【冗余券模板】
     *
     * <p>枚举类型: CreateLevelType</p>
     */
    @JsonProperty("CreateLevelType")
    @Schema(description = "券层级创建类别【冗余券模板】")
    private Integer createLevelType;

    /**
     * 券投放主体类型
     *
     * <p>枚举类型: PutInLevelType</p>
     */
    @JsonProperty("PutInLevelType")
    @Schema(description = "券投放主体类型")
    private Integer putInLevelType;

    /**
     * 是否支持优惠金额补差
true：支持，否则不支持
     */
    @JsonProperty("IsCompensation")
    @Schema(description = "是否支持优惠金额补差")
    private Boolean isCompensation;

    /**
     * 是否开启按补贴比例配置补差
true：开启，false：关闭
     */
    @JsonProperty("IsCompenScale")
    @Schema(description = "是否开启按补贴比例配置补差")
    private Boolean isCompenScale;

    /**
     * 是否支持转赠（true：支持，false：不支持）
     */
    @JsonProperty("IsDonation")
    @Schema(description = "是否支持转赠（true：支持，false：不支持）")
    private Boolean isDonation;

    /**
     * 商户ID（商户券有值）
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID（商户券有值）")
    private Long shopID;

    /**
     * 券中心的卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "券中心的卡券模板编号")
    private String ruleNo;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private double singleCosts;

    /**
     * 减免金额【代金券专用】
     */
    @JsonProperty("ReduceMoney")
    @Schema(description = "减免金额【代金券专用】")
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @JsonProperty("DiscountAmount")
    @Schema(description = "折扣额度【折扣券专用】")
    private Double discountAmount;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 可用时段描述
     */
    @JsonProperty("PartTimeDesc")
    @Schema(description = "可用时段描述")
    private String partTimeDesc;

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
     * 商场Logo
     */
    @JsonProperty("MallLogo")
    @Schema(description = "商场Logo")
    private String mallLogo;

    /**
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)")
    private double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)")
    private Long insteadTime;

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
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴")
    private double subsidy;

    /**
     * 展示类型
     *
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "展示类型")
    private Integer showType;

    /**
     * 是否全部业务都支持（true：全部业务都支持核销）
     */
    @JsonProperty("IsAllApplyBusiness")
    @Schema(description = "是否全部业务都支持（true：全部业务都支持核销）")
    private Boolean isAllApplyBusiness;

    /**
     * 支持核销的业务渠道集合
     */
    @JsonProperty("ApplyChannelList")
    @Schema(description = "支持核销的业务渠道集合")
    private List<Integer> applyChannelList;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     */
    @JsonProperty("GroupRuleNo")
    @Schema(description = "集团券模板编号【仅集团券模板分配到商场去的此列有值】")
    private String groupRuleNo;

    /**
     * 可转赠次数
     */
    @JsonProperty("DonationCount")
    @Schema(description = "可转赠次数")
    private Integer donationCount;

    /**
     * 渠道名称
     */
    @JsonProperty("ChannelName")
    @Schema(description = "渠道名称")
    private String channelName;

    /**
     * 适用商场集合
     */
    @JsonProperty("JoinMallList")
    @Schema(description = "适用商场集合")
    private List<JoinMall> joinMallList;

    /**
     * 适用商户集合
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "适用商户集合")
    private List<JoinShop> joinShopList;

    /**
     * 默认构造函数
     */
    public CouponDetailModel() {
        this.applyChannelList = new ArrayList<>();
        this.joinMallList = new ArrayList<>();
        this.joinShopList = new ArrayList<>();
    }
}
