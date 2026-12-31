package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.math.BigDecimal;
import java.util.List;

/**
 * 签到奖品设置VM
 */
@Data
@Schema(description = "签到奖品设置VM")
public class VoucherBonusViewModel {

    /**
     * 自增主键
     */
    @JsonProperty("ID")
    @Schema(description = "自增主键")
    private Long id;

    /**
     * 起始日期
     */
    @JsonProperty("StartDay")
    @Schema(description = "起始日期")
    private int startDay;

    /**
     * 截止日期
     */
    @JsonProperty("EndDay")
    @Schema(description = "截止日期")
    private int endDay;

    /**
     * 券名称/积分数
     */
    @JsonProperty("RewardTitle")
    @Schema(description = "券名称/积分数")
    private String rewardTitle;

    // region 券奖励

    /**
     * 券ID
     */
    @JsonProperty("CardVoucherID")
    @Schema(description = "券ID")
    private Long cardVoucherID;

    /**
     * 券种类名称
     */
    @JsonProperty("CardVoucherTypeName")
    @Schema(description = "券种类名称")
    private String cardVoucherTypeName;

    /**
     * 卡券类型ID
     */
    @JsonProperty("CardVoucherTypeID")
    @Schema(description = "卡券类型ID")
    private int cardVoucherTypeID;

    /**
     * 券编号
     */
    @JsonProperty("CardVoucherNo")
    @Schema(description = "券编号")
    private String cardVoucherNo;

    /**
     * 券封面图片
     */
    @JsonProperty("CardVoucherImg")
    @Schema(description = "券封面图片")
    private String cardVoucherImg;

    /**
     * 库存
     */
    @JsonProperty("Inventory")
    @Schema(description = "库存")
    private Long inventory;

    /**
     * 可用
     */
    @JsonProperty("Available")
    @Schema(description = "可用")
    private Long available;

    /**
     * 投放量
     */
    @JsonProperty("UseNumber")
    @Schema(description = "投放量")
    private Long useNumber;

    /**
     * 剩余投放量
     */
    @JsonProperty("BalanceUseNumber")
    @Schema(description = "剩余投放量")
    private Long balanceUseNumber;

    /**
     * 每日剩余上限
     */
    @JsonProperty("BalancePerDayLimite")
    @Schema(description = "每日剩余上限")
    private Long balancePerDayLimite;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    @Schema(description = "是否开启每日无限领取")
    private boolean isEDMaxGetInfinite;

    /**
     * 每日上限
     */
    @JsonProperty("PerDayLimite")
    @Schema(description = "每日上限")
    private Long perDayLimite;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    @Schema(description = "是否开启每人无限领取")
    private boolean isEPMaxGetInfinite;

    /**
     * 每人至多领取量
     */
    @JsonProperty("PerLimit")
    @Schema(description = "每人至多领取量")
    private Long perLimit;

    /**
     * 每人每日至多领取
     */
    @JsonProperty("EPEDMaxGet")
    @Schema(description = "每人每日至多领取")
    private Long epedMaxGet;

    /**
     * 发放方
     */
    @JsonProperty("Provide")
    @Schema(description = "发放方")
    private String provide;

    /**
     * 是否支持口令验证
     */
    @JsonProperty("IsSupportPassword")
    @Schema(description = "是否支持口令验证")
    private String isSupportPassword;

    /**
     * 券状态
     */
    @JsonProperty("CardVoucherStatus")
    @Schema(description = "券状态")
    private String cardVoucherStatus;

    /**
     * 发放方商户集合
     */
    @JsonProperty("ProvideShopList")
    @Schema(description = "发放方商户集合")
    private List<String> provideShopList;

    // endregion

    // region 积分奖励

    /**
     * 每位用户领取限制
     */
    @JsonProperty("GetLimit")
    @Schema(description = "每位用户领取限制")
    private Long getLimit;

    // endregion

    /**
     * 奖励类型
     * <p>枚举类型: RewardType</p>
     */
    @JsonProperty("RewardType")
    @Schema(description = "奖励类型")
    private Integer rewardType;

    /**
     * 卡券系统关联ID
     */
    @JsonProperty("RefID")
    @Schema(description = "卡券系统关联ID")
    private Long refID;
}
