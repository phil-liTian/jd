package com.jd.mallcoo.open.api.web.model.user.v2.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.Date;
import java.util.List;

/**
 * [消费增加积分接口]参数
 *
 * @author converted from C#
 */
@Data
public class PlusConsumeScoreParam {
    /**
     * 事物ID(当前应用下不得重复,保证提交的唯一性)
     */
    @JsonProperty("TransID")
    private String transID;

    /**
     * 手机号(与卡号任其选一必填)
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 微信OpenID
     */
    @JsonProperty("WxOpenID")
    private String wxOpenID;

    /**
     * 应付金额(参与积分的部分)
     */
    @JsonProperty("PayAmount")
    private Double payAmount;

    /**
     * 交易时间
     */
    @JsonProperty("TradeTime")
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private Date tradeTime;

    /**
     * 该商户在猫酷系统中的唯一编号(与CrmShopID、DevShopID任其选一必填)
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * 该商户在商场CRM系统中的唯一编号(与ShopID、DevShopID任其选一必填)
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 该商户在本开发者中的唯一编号,若使用此编号,则需提前将商户对应编号导入猫酷系统(与ShopID、CrmShopID任其选一必填)
     */
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * 交易流水号(同一posid下,交易流水号必须不同)
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * PosID
     */
    @JsonProperty("PosID")
    private String posID;

    /**
     * 订单总金额=应付金额+优惠金额
     */
    @JsonProperty("TotalAmount")
    private Double totalAmount;

    /**
     * 优惠金额
     */
    @JsonProperty("PromotionAmount")
    private Double promotionAmount;

    /**
     * 优惠明细
     */
    @JsonProperty("ConsumePromotionList")
    private List<ConsumePromotion> consumePromotionList;

    /**
     * 支付明细
     */
    @JsonProperty("ConsumePayList")
    private List<ConsumePay> consumePayList;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;

    /**
     * 渠道(1:平安付线上支付,2:pos,3:猫酷Pos盒子,4:CRM后台,5:口碑线上支付,6:线下CRM,7:新美大(美团),8:支付宝云Mall,9:微信商圈,10:积分商场,11:买单系统)
     */
    @JsonProperty("Channel")
    private Integer channel;

    /**
     * 积分渠道
     */
    @JsonProperty("BonusChannel")
    private Integer bonusChannel;

    @Data
    public static class ConsumePromotion {
        /**
         * 优惠金额
         */
        @JsonProperty("Amount")
        private Double amount;

        /**
         * 优惠类型
         */
        @JsonProperty("Type")
        private String type;

        /**
         * 优惠名称
         */
        @JsonProperty("Name")
        private String name;
    }

    @Data
    public static class ConsumePay {
        /**
         * 支付金额
         */
        @JsonProperty("Amount")
        private Double amount;

        /**
         * 支付方式
         */
        @JsonProperty("Type")
        private String type;

        /**
         * 支付名称
         */
        @JsonProperty("Name")
        private String name;
    }
}
