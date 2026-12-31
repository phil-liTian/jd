package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;
import java.util.List;

/**
 * 退货退积分请求
 */
@Data
public class ReturnConsumeForOpenRequest {
    private SerialNumberWeak serialNumberWeak;
    private String returnSerialNo;
    private Double returnAmount;
    private Integer channel;
    private String thirdPartyID;
    private String thirdPartyName;
    private Boolean isAmountDifference;
    private Boolean isOnlyCheck;
    private Boolean isCheckFullGift;
    private List<ConsumePay> consumePayList;

    @Data
    public static class ConsumePay {
        private String payType;
        private Double amount;
    }
}