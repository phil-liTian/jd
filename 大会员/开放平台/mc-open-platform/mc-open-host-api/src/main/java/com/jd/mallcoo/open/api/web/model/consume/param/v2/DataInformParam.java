package com.jd.mallcoo.open.api.web.model.consume.param.v2;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.api.web.model.consume.model.ConsumePay;
import com.jd.mallcoo.open.api.web.model.consume.model.ConsumePromotion;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;
import java.util.List;

/**
 * 消费数据通知参数 V2
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class DataInformParam {

    /**
     * 交易(事物)ID(当前应用下不得重复,保证提交的唯一性)
     */
    @JsonProperty("TransID")
    private String transID;

    /**
     * 消费时间
     */
    @JsonProperty("TradeTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date tradeTime;

    /**
     * 应付金额(参与积分的部分)
     */
    @JsonProperty("PayAmount")
    private Double payAmount;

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
     * pos机编号
     */
    @JsonProperty("PosID")
    private String posID;

    /**
     * 交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 订单总金额=应付金额+优惠金额
     */
    @JsonProperty("TotalAmount")
    private Double totalAmount;

    /**
     * 优惠明细
     */
    @JsonProperty("ConsumePromotionList")
    private List<ConsumePromotion> consumePromotionList;

    /**
     * 优惠金额
     */
    @JsonProperty("PromotionAmount")
    private Double promotionAmount;

    /**
     * 支付明细
     */
    @JsonProperty("ConsumePayList")
    private List<ConsumePay> consumePayList;
}
