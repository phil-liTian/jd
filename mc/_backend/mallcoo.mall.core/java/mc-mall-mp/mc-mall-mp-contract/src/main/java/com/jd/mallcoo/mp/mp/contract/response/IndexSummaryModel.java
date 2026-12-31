package com.jd.mallcoo.mp.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * MP-首页汇总统计
 *
 * @author mallcoo
 */
@Data
@Schema(description = "MP-首页汇总统计")
public class IndexSummaryModel {

    /**
     * MallID
     */
    @JsonProperty("MallID")
    @Schema(description = "MallID")
    private Long mallID;

    /**
     * 上线至今-净关注用户数(旧)
     */
    @JsonProperty("TillNow_NetFollowCount")
    @Schema(description = "上线至今-净关注用户数(旧)")
    private Integer tillNowNetFollowCount;

    /**
     * 上线至今-净关注用户数(新)
     */
    @JsonProperty("TillNow_WXCount")
    @Schema(description = "上线至今-净关注用户数(新)")
    private Integer tillNowWXCount;

    /**
     * 本年-新增粉丝数
     */
    @JsonProperty("ThisYear_FollowCount")
    @Schema(description = "本年-新增粉丝数")
    private Integer thisYearFollowCount;

    /**
     * 上线至今-新增会员数
     */
    @JsonProperty("TillNow_MemberCount")
    @Schema(description = "上线至今-新增会员数")
    private Long tillNowMemberCount;

    /**
     * 本年-新增会员数
     */
    @JsonProperty("ThisYear_MemberCount")
    @Schema(description = "本年-新增会员数")
    private Long thisYearMemberCount;

    /**
     * 本年-会员增加积分数
     */
    @JsonProperty("ThisYear_AddBonus")
    @Schema(description = "本年-会员增加积分数")
    private Long thisYearAddBonus;

    /**
     * 本年-会员使用积分数
     */
    @JsonProperty("ThisYear_UseBonus")
    @Schema(description = "本年-会员使用积分数")
    private Long thisYearUseBonus;

    /**
     * 本年-券领取数
     */
    @JsonProperty("ThisYear_RecieveCount")
    @Schema(description = "本年-券领取数")
    private Integer thisYearRecieveCount;

    /**
     * 本年-券核销数
     */
    @JsonProperty("ThisYear_VerificateCount")
    @Schema(description = "本年-券核销数")
    private Integer thisYearVerificateCount;

    /**
     * 本年-券核销率
     */
    @JsonProperty("ThisYear_VerificateRate")
    @Schema(description = "本年-券核销率")
    private BigDecimal thisYearVerificateRate;

    /**
     * 本年-团购购买笔数
     */
    @JsonProperty("ThisYear_SaleCount")
    @Schema(description = "本年-团购购买笔数")
    private Integer thisYearSaleCount;

    /**
     * 本年-团购购买金额
     */
    @JsonProperty("ThisYear_SaleAmount")
    @Schema(description = "本年-团购购买金额")
    private BigDecimal thisYearSaleAmount;

    /**
     * 本年-停车缴费成功笔数
     */
    @JsonProperty("ThisYear_AmontTimes")
    @Schema(description = "本年-停车缴费成功笔数")
    private Integer thisYearAmontTimes;

    /**
     * 本年-实缴停车费金额
     */
    @JsonProperty("ThisYear_OrderPrice")
    @Schema(description = "本年-实缴停车费金额")
    private BigDecimal thisYearOrderPrice;

    /**
     * 本年-积分兑换使用积分数
     */
    @JsonProperty("ThisYear_GiftBonus")
    @Schema(description = "本年-积分兑换使用积分数")
    private Long thisYearGiftBonus;

    /**
     * 本年-线上礼品兑换笔数
     */
    @JsonProperty("ThisYear_GiftNumber")
    @Schema(description = "本年-线上礼品兑换笔数")
    private Long thisYearGiftNumber;
}
