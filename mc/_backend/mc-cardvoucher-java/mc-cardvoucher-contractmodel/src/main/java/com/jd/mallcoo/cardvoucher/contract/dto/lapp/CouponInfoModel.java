package com.jd.mallcoo.cardvoucher.contract.dto.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.contract.dto.history.GraphicDesc;
import com.jd.mallcoo.cardvoucher.contract.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import com.jd.mallcoo.cardvoucher.contract.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalTime;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 券详细信息【C端】
 */
@Data
@Schema(description = "券详细信息【C端】")
public class CouponInfoModel {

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
     * 微信审核状态
     *
     * <p>枚举类型: CheckState</p>
     */
    @JsonProperty("WXCheckState")
    @Schema(description = "微信审核状态")
    private Integer wxCheckState;

    /**
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)")
    private BigDecimal insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)")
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
     * 微信card_id
     */
    @JsonProperty("WXCardID")
    @Schema(description = "微信card_id")
    private String wxCardID;

    /**
     * 是否发送到微信
     */
    @JsonProperty("IsSendWX")
    @Schema(description = "是否发送到微信")
    private Boolean isSendWX;

    /**
     * 是否需要校验使用者手机
     */
    @JsonProperty("IsVerifyPhone")
    @Schema(description = "是否需要校验使用者手机")
    private Boolean isVerifyPhone;

    /**
     * 卡券ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券ID")
    private Long id;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 平台类型（领取平台）
     *
     * <p>枚举类型: OPType</p>
     */
    @JsonProperty("OPType")
    @Schema(description = "平台类型（领取平台）")
    private Integer opType;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     *
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 核销商户名称
     */
    @JsonProperty("OperatorShopName")
    @Schema(description = "核销商户名称")
    private String operatorShopName;

    /**
     * 核销商场名称
     */
    @JsonProperty("OperatorMallName")
    @Schema(description = "核销商场名称")
    private String operatorMallName;

    /**
     * 核销人名称
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称")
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
     * 投放券模板ID【不得传输到客户端存储】
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放券模板ID【不得传输到客户端存储】")
    private Long picmid;

    /**
     * 微信领取状态
     *
     * <p>枚举类型: ReceiveState</p>
     */
    @JsonProperty("WXReceiveState")
    @Schema(description = "微信领取状态")
    private Integer wxReceiveState;

    /**
     * 每日可用时段
     */
    @JsonProperty("DPTList")
    @Schema(description = "每日可用时段")
    private List<DailyPartTime> dptList;

    /**
     * 默认构造函数
     */
    public CouponInfoModel() {
        this.graphicDescList = new ArrayList<>();
        this.partTimeList = new ArrayList<>();
        this.joinShopList = new ArrayList<>();
        this.dptList = new ArrayList<>();
    }
}
