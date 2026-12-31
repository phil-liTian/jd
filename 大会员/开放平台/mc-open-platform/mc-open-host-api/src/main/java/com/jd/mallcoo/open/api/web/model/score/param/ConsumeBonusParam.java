package com.jd.mallcoo.open.api.web.model.score.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 消费积分事件参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ConsumeBonusParam {

    /**
     * 卡引用ID
     */
    @JsonProperty("CardRefID")
    private String cardRefID;

    /**
     * 引用ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private Integer bonus;

    /**
     * 当前积分
     */
    @JsonProperty("CurrentBonus")
    private Integer currentBonus;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 金额
     */
    @JsonProperty("Amount")
    private Double amount;

    /**
     * 交易编号
     */
    @JsonProperty("TradeNo")
    private String tradeNo;

    /**
     * 交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 设备ID
     */
    @JsonProperty("DeviceID")
    private String deviceID;

    /**
     * 交易时间
     */
    @JsonProperty("TradeTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime tradeTime;

    /**
     * 交易ID
     */
    @JsonProperty("TradeID")
    private String tradeID;

    /**
     * 消费积分来源
     */
    @JsonProperty("ConsBonusOrigin")
    private Integer consBonusOrigin;

    /**
     * 应用渠道ID
     */
    @JsonProperty("AppChannelID")
    private Long appChannelID;

    /**
     * 应用渠道名称
     */
    @JsonProperty("AppChannelName")
    private String appChannelName;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;

    /**
     * 业务来源ID
     */
    @JsonProperty("BusinessSourceID")
    private Integer businessSourceID;

    /**
     * 业务来源数据
     */
    @JsonProperty("BusinessSourceData")
    private String businessSourceData;

    /**
     * 基础消费积分
     */
    @JsonProperty("BasicConsumeBonus")
    private Integer basicConsumeBonus;

    /**
     * 卡类型ID
     */
    @JsonProperty("CardTypeID")
    private Long cardTypeID;

    /**
     * 消费照片列表
     */
    @JsonProperty("ConsumePhotoList")
    private List<String> consumePhotoList;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 积分活动规则信息列表
     */
    @JsonProperty("MBonusActivityRuleInfoList")
    private List<MBonusActivityRuleInfo> mBonusActivityRuleInfoList;
}
