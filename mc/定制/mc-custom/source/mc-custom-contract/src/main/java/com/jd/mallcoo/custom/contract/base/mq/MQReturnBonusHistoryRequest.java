package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.json.LenientLongListDeserializer;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;


/**
 * @author liuxiaoqing45
 * @date 2025-04-09
 */
@ApiModel(value = "退货退积分事件")
public class MQReturnBonusHistoryRequest {

    /**
     * 编号
     */
    @ApiModelProperty(value = "编号")
    @JsonProperty("ID")
    private long id;

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID")
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 商场名称
     */
    @ApiModelProperty(value = "商场名称")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 商家ID
     */
    @ApiModelProperty(value = "商家ID")
    @JsonProperty("ShopID")
    private Long shopId;

    /**
     * 商家名称
     */
    @ApiModelProperty(value = "商家名称")
    @JsonProperty("ShopName")
    private String shopName;

    /**
     * 商户编号（ShopID、ShopCode）
     */
    @ApiModelProperty(value = "商户编号（ShopID、ShopCode）")
    @JsonProperty("ShopCode")
    private String shopCode;

    /**
     * 会员卡No
     */
    @ApiModelProperty(value = "会员卡No")
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 用户手机
     */
    @ApiModelProperty(value = "用户手机")
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额")
    @JsonProperty("ConsumeAmount")
    private double consumeAmount;

    /**
     * 交易时间
     */
    @ApiModelProperty(value = "交易时间")
    @JsonProperty("TradeTime")
    private String tradeTime;
    public LocalDateTime TimeTradeTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(this.tradeTime.replace("T", " ").replace("+08:00", ""), "");
    }
    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    @JsonProperty("UID")
    private long uid;

    /**
     * 用户姓名
     */
    @ApiModelProperty(value = "用户姓名")
    @JsonProperty("UserName")
    private String userName;

    /**
     * 退金额
     */
    @ApiModelProperty(value = "退金额")
    @JsonProperty("ReturnAmount")
    private double returnAmount;

    /**
     * 交易ID
     */
    @ApiModelProperty(value = "交易ID")
    @JsonProperty("TradeID")
    private String tradeId;

    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     */
    @ApiModelProperty(value = "交易流水号（监听盒子生成的唯一的交易流水号）")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 外部退货单号
     */
    @ApiModelProperty(value = "外部退货单号")
    @JsonProperty("ReturnSerialNo")
    private String returnSerialNo;

    /**
     * 消费积分表关联ID
     */
    @ApiModelProperty(value = "消费积分表关联ID")
    @JsonProperty("ConsBonusHistoryID")
    private long consBonusHistoryId;

    /**
     * 扣除消费积分
     */
    @ApiModelProperty(value = "扣除消费积分")
    @JsonProperty("ComsumeBonus")
    private double comsumeBonus;

    /**
     * 实际扣除积分
     */
    @ApiModelProperty(value = "实际扣除积分")
    @JsonProperty("RealBonus")
    private double realBonus;

    /**
     * 当前退单ID(亿为开始)
     */
    @ApiModelProperty(value = "当前退单ID(亿为开始)")
    @JsonProperty("CurrentReturnID")
    private long currentReturnId;

    /**
     * 退货时间（事件发生时间）
     */
    @ApiModelProperty(value = "退货时间（事件发生时间）")
    @JsonProperty("CreateTime")
    private String createTime;
    public LocalDateTime TimeCreateTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(this.createTime.replace("T", " ").replace("+08:00", "").replaceFirst("\\.\\d+",""), "");
    }
    /**
     * 渠道
     * 枚举类型：ReturnChannelType
     */
    @ApiModelProperty(value = "渠道")
    @JsonProperty("Channel")
    private int channel;

    /**
     * 可用商场集合【扩展字段，非 MQ 原生字段】
     * 由 MQ 订阅平台在推送消息体中额外配置（如 [10228,11203]），用于定制功能判定当前消息所属商场是否在可用范围内；
     * 未配置（null/空）表示不做商场限制。
     * 兼容平台只能填字符串的情形："[10228,11203]"、"10228"、"10228,11203" 均可正确解析，见 LenientLongListDeserializer。
     */
    @ApiModelProperty(value = "可用商场集合（扩展字段，如 [10228,11203]）")
    @JsonProperty("MallList")
    @JsonDeserialize(using = LenientLongListDeserializer.class)
    private List<Long> mallList;

    public List<Long> getMallList() {
        return mallList;
    }

    @JsonDeserialize(using = LenientLongListDeserializer.class)
    public void setMallList(List<Long> mallList) {
        this.mallList = mallList;
    }

    public String getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(String tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public double getConsumeAmount() {
        return consumeAmount;
    }

    public void setConsumeAmount(double consumeAmount) {
        this.consumeAmount = consumeAmount;
    }

    public long getUid() {
        return uid;
    }

    public void setUid(long uid) {
        this.uid = uid;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public double getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(double returnAmount) {
        this.returnAmount = returnAmount;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getReturnSerialNo() {
        return returnSerialNo;
    }

    public void setReturnSerialNo(String returnSerialNo) {
        this.returnSerialNo = returnSerialNo;
    }

    public long getConsBonusHistoryId() {
        return consBonusHistoryId;
    }

    public void setConsBonusHistoryId(long consBonusHistoryId) {
        this.consBonusHistoryId = consBonusHistoryId;
    }

    public double getComsumeBonus() {
        return comsumeBonus;
    }

    public void setComsumeBonus(double comsumeBonus) {
        this.comsumeBonus = comsumeBonus;
    }

    public double getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(double realBonus) {
        this.realBonus = realBonus;
    }

    public long getCurrentReturnId() {
        return currentReturnId;
    }

    public void setCurrentReturnId(long currentReturnId) {
        this.currentReturnId = currentReturnId;
    }

    public int getChannel() {
        return channel;
    }

    public void setChannel(int channel) {
        this.channel = channel;
    }
}
