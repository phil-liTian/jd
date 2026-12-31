package com.jd.mallcoo.open.api.web.model.incentive;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 上传不可参与线上满赠的消费数据 入参
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UploadConsumeParam {

    /**
     * 交易ID（唯一订单ID）（TradeNo）
     */
    @JsonProperty("TransID")
    private String transID;

    /**
     * 消费时间【必填】
     */
    @JsonProperty("TradeTime")
    private Date tradeTime;

    /**
     * 消费金额【必填】
     */
    @JsonProperty("TradeAmount")
    private Double tradeAmount;

    /**
     * pos机编号【选填】（根据商场判重需要进行填写）
     */
    @JsonProperty("PosID")
    private String posID;

    /**
     * 交易流水号【选填】（根据商场判重需要进行填写，弱于交易单号相同，则传相同的值）
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 猫酷核销商户ID【选填】 【商户核销三选一】
     */
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * CRM商户编号【选填】 【商户核销三选一】
     */
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 开发者商户编号【选填】 【商户核销三选一】
     */
    @JsonProperty("DevShopID")
    private String devShopID;
}
