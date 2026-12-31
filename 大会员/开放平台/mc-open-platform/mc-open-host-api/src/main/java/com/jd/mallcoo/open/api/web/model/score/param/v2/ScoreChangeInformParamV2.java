package com.jd.mallcoo.open.api.web.model.score.param.v2;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 积分变更通知参数 V2
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ScoreChangeInformParamV2 {

    /**
     * 交易ID
     */
    @JsonProperty("TransID")
    private String transID;

    /**
     * 第三方卡ID
     */
    @JsonProperty("ThirdPartyCardID")
    private String thirdPartyCardID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 支付金额
     */
    @JsonProperty("PayAmount")
    private Double payAmount;

    /**
     * CRM商户ID
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 积分
     */
    @JsonProperty("Score")
    private Integer score;

    /**
     * 积分事件
     */
    @JsonProperty("ScoreEvent")
    private Integer scoreEvent;

    /**
     * 交易时间
     */
    @JsonProperty("TradeTime")
    private String tradeTime;

    /**
     * 交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * POS机ID
     */
    @JsonProperty("PosID")
    private String posID;

    /**
     * 退货时间
     */
    @JsonProperty("ReturnTime")
    private String returnTime;

    /**
     * 退货金额
     */
    @JsonProperty("ReturnAmount")
    private Double returnAmount;

    /**
     * 积分渠道
     */
    @JsonProperty("BonusChannel")
    private Integer bonusChannel;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;

    /**
     * 订单总金额
     */
    @JsonProperty("TotalAmount")
    private Double totalAmount;

    /**
     * 优惠总金额
     */
    @JsonProperty("PromotionAmount")
    private Double promotionAmount;

    /**
     * 消费优惠列表
     */
    @JsonProperty("ConsumePromotionList")
    private List<ConsumePromotion> consumePromotionList;

    /**
     * 消费支付列表
     */
    @JsonProperty("ConsumePayList")
    private List<ConsumePay> consumePayList;
}
