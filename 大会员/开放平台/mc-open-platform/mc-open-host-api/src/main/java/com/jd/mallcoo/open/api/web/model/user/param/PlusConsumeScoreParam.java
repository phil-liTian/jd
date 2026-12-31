package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.Date;

/**
 * 消费增加积分参数
 */
@Data
public class PlusConsumeScoreParam {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 交易号
     */
    @JsonProperty("TradeNO")
    private String tradeNO;

    /**
     * 事务ID
     */
    @JsonProperty("TransID")
    private String transID;

    /**
     * 消费金额
     */
    @JsonProperty("Amount")
    private Double amount;

    /**
     * 猫酷商户ID
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * CRM商户ID
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 开发者商户ID
     */
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * 交易时间
     */
    @JsonProperty("TradeTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date tradeTime;

    /**
     * POS机ID
     */
    @JsonProperty("PosID")
    private String posID;

    /**
     * 交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 积分渠道
     */
    @JsonProperty("BonusChannel")
    private Integer bonusChannel;

    /**
     * 支付类型
     */
    @JsonProperty("PayType")
    private Integer payType;
}
