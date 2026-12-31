package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.TuanDetailDto;
import com.jd.mallcoo.tuan.api.contract.dto.TuanGoodsDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class TuanConfirmDetailModel {
    @Schema(description = "服务器时间")
    @JsonProperty("ServerTime")
    private long serverTime;

    @Schema(description = "团购")
    @JsonProperty("Tuan")
    private TuanDetailDto tuan;

    @Schema(description = "商品集合")
    @JsonProperty("TuanGoods")
    private List<TuanGoodsDto> tuanGoods;

    @Schema(description = "团购是否有限购")
    @JsonProperty("IsLimit")
    private boolean isLimit;

    @Schema(description = "限购数量")
    @JsonProperty("BuyLimit")
    private int buyLimit;

    @Schema(description = "显示退款")
    @JsonProperty("DisplayRefund")
    private boolean displayRefund;

    @Schema(description = "使用新支付流程")
    @JsonProperty("NewPay")
    private boolean newPay;

    @Schema(description = "是否已预约提醒")
    @JsonProperty("Applied")
    private boolean applied;

    @Schema(description = "商场配置的付费会员名称")
    @JsonProperty("PaidMembersName")
    private String paidMembersName;

    @Schema(description = "总积分")
    @JsonProperty("TotalScore")
    private long totalScore;

    @Schema(description = "购买机会数量")
    @JsonProperty("BuyChanceTotalLimit")
    private int buyChanceTotalLimit;

    @Schema(description = "是否营销活动购买机会限购")
    @JsonProperty("IsBuyChanceLimit")
    private boolean isBuyChanceLimit;

    @Schema(description = "可使用的购买机会")
    @JsonProperty("CanUseBuyChance")
    private int canUseBuyChance;

    @Schema(description = "额外机会说明")
    @JsonProperty("ExtraChanceDesc")
    private String extraChanceDesc;

    @Schema(description = "是否开启买家留言")
    @JsonProperty("IsOpenBuyerMsg")
    private boolean isOpenBuyerMsg;
}
