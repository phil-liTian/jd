package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.JumpButton;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.RemarkNodeShowOut;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.UseButton;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model.GetShopByCVRIDModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * 根据ID获取券详情 回参
 */
@Data
public class GetDetailByIDModel {

    @JsonProperty("ID")
    @Schema(description = "券ID")
    private long id;

    /**
     * 券类型枚举值
     */
    @JsonProperty("TypeID")
    @Schema(description = "券类型枚举值")
    private int typeID;

    /**
     * 券类型简称
     */
    @JsonProperty("TypeName")
    @Schema(description = "券类型简称")
    private String typeName;

    /**
     * 券类型描述
     */
    @JsonProperty("TypeDesc")
    @Schema(description = "券类型描述")
    private String typeDesc;

    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private BigDecimal singleCosts;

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
     * 有效期描述
     */
    @JsonProperty("ValidityPeriodDesc")
    @Schema(description = "有效期描述")
    private String validityPeriodDesc;

    /**
     * 有效期开始时间描述【老，兼容小程序老版写法】
     */
    @JsonProperty("ValidityPeriodStart")
    @Schema(description = "有效期开始时间描述【老，兼容小程序老版写法】")
    private String validityPeriodStart;

    /**
     * 有效期截止时间描述【老，兼容小程序老版写法】
     */
    @JsonProperty("ValidityPeriodEnd")
    @Schema(description = "有效期截止时间描述【老，兼容小程序老版写法】")
    private String validityPeriodEnd;

    /**
     * 有效期开始时间描述【新】
     */
    @JsonProperty("ValidityPeriodStartNew")
    @Schema(description = "有效期开始时间描述【新】")
    private String validityPeriodStartNew;

    /**
     * 有效期截止时间描述【新】
     */
    @JsonProperty("ValidityPeriodEndNew")
    @Schema(description = "有效期截止时间描述【新】")
    private String validityPeriodEndNew;

    @JsonProperty("OverdueTimeDesc")
    @Schema(description = "过期时间描述")
    private String overdueTimeDesc;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    private LocalDateTime overdueTime;

    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    @JsonProperty("PartTime")
    @Schema(description = "适用时段")
    private String partTime;

    /**
     * 场次信息【场次券专用】
     */
    @JsonProperty("EntranceVoucherInfo")
    @Schema(description = "场次信息【场次券专用】")
    private String entranceVoucherInfo;

    /**
     * 适用时段[开始]
     */
    @JsonProperty("TimeBegin")
    @Schema(description = "适用时段[开始]")
    private LocalTime[] timeBegin;

    /**
     * 适用时段[结束]
     */
    @JsonProperty("TimeEnd")
    @Schema(description = "适用时段[结束]")
    private LocalTime[] timeEnd;

    /**
     * 星期(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("Week")
    @Schema(description = "星期(存储：1 [代表周一]，2 [代表周二]...)")
    private int[] week;

    /**
     * 每日可用时段
     */
    @JsonProperty("DPTList")
    @Schema(description = "每日可用时段")
    private List<DailyPartTime> dptList;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)")
    private List<Integer> partTimeList;

    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;

    /**
     * 使用状态（单券状态）1:已使用 2:已过期 3:未使用
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）1:已使用 2:已过期 3:未使用")
    private int useState;

    /**
     * 状态
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private Integer state;

    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令核销")
    private Boolean isPwdForVerify;

    /**
     * 操作提示 / 使用提示说明
     */
    @JsonProperty("OperationTips")
    @Schema(description = "操作提示 / 使用提示说明")
    private String operationTips;

    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 保存分割的码
     */
    @JsonProperty("SplitVCode")
    @Schema(description = "保存分割的码")
    private String splitVCode;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private int verification;

    /**
     * 二维码or条形码地址
     */
    @JsonProperty("imgUrl")
    @Schema(description = "二维码or条形码地址")
    private String imgUrl;

    /**
     * 规则ID
     */
    @JsonProperty("cvrID")
    @Schema(description = "规则ID")
    private long cvrID;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private String operatorTime;

    /**
     * 核销商场名称
     */
    @JsonProperty("OperatorMallName")
    @Schema(description = "核销商场名称")
    private String operatorMallName;

    /**
     * 核销商户名称
     */
    @JsonProperty("OperatorShopName")
    @Schema(description = "核销商户名称")
    private String operatorShopName;

    /**
     * 核销商户ID
     */
    @JsonProperty("OperatorShopID")
    @Schema(description = "核销商户ID")
    private long operatorShopID;

    /**
     * 商户列表
     * @deprecated 废弃，改为使用 MallShopList
     */
    @Deprecated
    @JsonProperty("ShopListDic")
    @Schema(description = "商户列表(废弃)")
    private String[] shopListDic;

    /**
     * 商场及其商户集合
     */
    @JsonProperty("MallShopList")
    @Schema(description = "商场及其商户集合")
    private List<GetShopByCVRIDModel> mallShopList;

    /**
     * 有效期
     */
    @JsonProperty("expDate")
    @Schema(description = "有效期")
    private String expDate;

    /**
     * 券码展示类型
     */
    @JsonProperty("ShowType")
    @Schema(description = "券码展示类型")
    private int showType;

    //region 券适用业务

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

    //endregion

    /**
     * 券Logo集合
     * @deprecated 废弃，改为调用方自己从MallLogo或JoinShopList中拿
     */
    @Deprecated
    @JsonProperty("LogoList")
    @Schema(description = "券Logo集合(废弃)")
    private List<String> logoList;

    /**
     * 商场Logo
     */
    @JsonProperty("MallLogo")
    @Schema(description = "商场Logo")
    private String mallLogo;

    /**
     * 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
     */
    @JsonProperty("IsPartTimeUse")
    @Schema(description = "是否为部分时段可用（true：部分时段可用，false：所有时段可用）")
    private Boolean isPartTimeUse;

    //region 停车券专用字段

    /**
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)")
    private BigDecimal insteadMoney;

    /**
     * 抵消时长(分钟)
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时长(分钟)")
    private long insteadTime;

    //endregion

    /**
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴")
    private BigDecimal subsidy;

    /**
     * 券平台类别
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别")
    private int platformType;

    /**
     * 券使用按钮
     */
    @JsonProperty("UseButton")
    @Schema(description = "券使用按钮")
    private UseButton useButton;

    //region 备用字段

    /**
     * 备用字段1
     */
    @JsonProperty("Remark1")
    @Schema(description = "备用字段1")
    private RemarkNodeShowOut remark1;

    /**
     * 备用字段2
     */
    @JsonProperty("Remark2")
    @Schema(description = "备用字段2")
    private RemarkNodeShowOut remark2;

    /**
     * 备用字段3
     */
    @JsonProperty("Remark3")
    @Schema(description = "备用字段3")
    private RemarkNodeShowOut remark3;

    /**
     * 备用字段4
     */
    @JsonProperty("Remark4")
    @Schema(description = "备用字段4")
    private RemarkNodeShowOut remark4;

    /**
     * 备用字段5
     */
    @JsonProperty("Remark5")
    @Schema(description = "备用字段5")
    private RemarkNodeShowOut remark5;

    /**
     * 备用字段6
     */
    @JsonProperty("Remark6")
    @Schema(description = "备用字段6")
    private RemarkNodeShowOut remark6;

    /**
     * 备用字段7
     */
    @JsonProperty("Remark7")
    @Schema(description = "备用字段7")
    private RemarkNodeShowOut remark7;

    /**
     * 备用字段8
     */
    @JsonProperty("Remark8")
    @Schema(description = "备用字段8")
    private RemarkNodeShowOut remark8;

    /**
     * 备用字段9
     */
    @JsonProperty("Remark9")
    @Schema(description = "备用字段9")
    private RemarkNodeShowOut remark9;

    /**
     * 备用字段10
     */
    @JsonProperty("Remark10")
    @Schema(description = "备用字段10")
    private RemarkNodeShowOut remark10;

    //endregion

    //region 转赠配置

    /**
     * 是否支持转赠（true：支持，false：不支持）
     */
    @JsonProperty("IsDonation")
    @Schema(description = "是否支持转赠（true：支持，false：不支持）")
    private Boolean isDonation;

    //endregion

    //region 券使用范围设置

    /**
     * 是否开启使用范围（true：开启，false：不开启）
     */
    @JsonProperty("IsUseDist")
    @Schema(description = "是否开启使用范围（true：开启，false：不开启）")
    private boolean isUseDist;

    //endregion

    /**
     * 跳转按钮
     */
    @JsonProperty("JumpButton")
    @Schema(description = "跳转按钮")
    private JumpButton jumpButton;

    /**
     * 服务器时间
     */
    @JsonProperty("ServerTime")
    @Schema(description = "服务器时间")
    private LocalDateTime serverTime;
}
