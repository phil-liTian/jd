package com.jd.mallcoo.open.api.web.client.consume.request;

import com.jd.mallcoo.open.api.web.model.consume.model.ConsumePay;
import com.jd.mallcoo.open.api.web.model.consume.model.ConsumePromotion;
import lombok.Data;

import java.util.Date;
import java.util.List;

/**
 * 消费数据提交请求 V2
 * 转换自 C# Mc.Consume.Service.ContractModel.ConsumeRequestV2
 */
@Data
public class ConsumeRequestV2 {
    private Long mallID;
    private Long userID;
    private Long shopID;
    private String shopCode;
    private String tradeNO;
    private Double payAmount;
    private Date tradeTime;
    private String deviceID;
    private String tradeSerialNo;
    private Boolean isComplate;
    private Integer channel;
    private String appChannelID;
    private String appChannelName;
    private Double totalAmount;
    private Double promotionAmount;
    private List<ConsumePromotion> consumePromotionList;
    private List<ConsumePay> consumePayList;
    private Integer bonusChannel;
    private Integer businessSourceID;
    private String businessSourceData;
    private String desc;
}
