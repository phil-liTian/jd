package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;
import java.util.Date;
import java.util.List;

/**
 * 消费积分MQ请求
 */
@Data
public class ConsumeBonusMQRequest {
    private String cardRefID;
    private String refID;
    private String mobile;
    private Long mallID;
    private Double bonus;
    private Double currentBonus;
    private Long shopID;
    private Double amount;
    private String tradeNo;
    private String tradeSerialNo;
    private String deviceID;
    private Date tradeTime;
    private String tradeID;
    private Integer consBonusOrigin;
    private String appChannelID;
    private String appChannelName;
    private String desc;
    private Integer businessSourceID;
    private String businessSourceData;
    private Double basicConsumeBonus;
    private Long cardTypeID;
    private List<String> consumePhotoList;
    private Date createTime;
    private List<BonusActivityRuleInfo> mBonusActivityRuleInfoList;

    @Data
    public static class BonusActivityRuleInfo {
        private Long ruleID;
        private String ruleName;
        private Double bonus;
    }
}