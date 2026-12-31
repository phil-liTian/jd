package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.contract.request.consume.ConsumePayCModel;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;

public class GetConsumeBonusEntity {
    /// <summary>
    /// 应用一级渠道
    /// </summary>
    private String channel1;
    /// <summary>
    /// 应用二级渠道
    /// </summary>
    private String channel2;
    /// <summary>
    /// 应用三级渠道
    /// </summary>
    private String channel3;
    /// <summary>
    /// 拓展渠道
    /// </summary>
    private String expand;
    /// <summary>
    /// 项目ID
    /// </summary>
    private Long projectID;
    /// <summary>
    /// 商户ID
    /// </summary>
    private Long shopID;
    /// <summary>
    /// 第三方商户编号
    /// </summary>
    private String shopCode;
    /// <summary>
    /// 用户ID
    /// </summary>
    private Long userID;
    /// <summary>
    /// 消费金额
    /// </summary>
    private BigDecimal amount;
    /// <summary>
    /// 内部交易单号
    /// </summary>
    private String tradeID;

    /// <summary>
    /// 交易单号
    /// </summary>
    private String tradeNo;
    /// <summary>
    /// 交易流水号
    /// </summary>
    private String tradeSerialNo;
    /// <summary>
    ///设备ID
    /// </summary>
    private String deviceID;
    /// <summary>
    /// 交易时间
    /// </summary>
    private LocalDateTime tradeTime;
    /// <summary>
    /// 描述
    /// </summary>
    private String desc;
    /// <summary>
    /// 预留拓展字段
    /// </summary>
    private String other;
    /// 操作人ID
    /// </summary>
    private Long opreateUserID;
    /// <summary>
    /// 操作人UserName
    /// </summary>
    private String opreateUserName;
    /// <summary>
    /// 积分动作
    /// </summary>
    private Integer bonusAction;
    /// <summary>
    /// 消费积分来源
    /// </summary>
    private Integer consBonusOrigin;

    /// <summary>
    /// 其它条件集合
    /// </summary>
    private Map<Integer, List<String>> dicExternalSystemType;
    /// <summary>
    /// 业务来源ID{开放平台：1}
    /// </summary>
    private String businessSourceID;
    /// <summary>
    /// 业务来源自定义数据
    /// </summary>
    private String businessSourceData;

    /**
     * 应用渠道ID
     */
    private String appChannelId;

    /**
     * 应用渠道名称
     */
    private String appChannelName;

    /**
     * 购物小票列表
     */
    private List<String> consumePhotoList;

    private String refId;

    /**
     * 支付明细
     */
    private List<ConsumePayCModel> consumePay;


    public String getChannel1() {
        return channel1;
    }

    public void setChannel1(String channel1) {
        this.channel1 = channel1;
    }

    public String getChannel2() {
        return channel2;
    }

    public void setChannel2(String channel2) {
        this.channel2 = channel2;
    }

    public String getChannel3() {
        return channel3;
    }

    public void setChannel3(String channel3) {
        this.channel3 = channel3;
    }

    public String getExpand() {
        return expand;
    }

    public void setExpand(String expand) {
        this.expand = expand;
    }

    public Long getProjectID() {
        return projectID;
    }

    public void setProjectID(Long projectID) {
        this.projectID = projectID;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public String getTradeID() {
        return tradeID;
    }

    public void setTradeID(String tradeID) {
        this.tradeID = tradeID;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getDeviceID() {
        return deviceID;
    }

    public void setDeviceID(String deviceID) {
        this.deviceID = deviceID;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public Long getOpreateUserID() {
        return opreateUserID;
    }

    public void setOpreateUserID(Long opreateUserID) {
        this.opreateUserID = opreateUserID;
    }

    public String getOpreateUserName() {
        return opreateUserName;
    }

    public void setOpreateUserName(String opreateUserName) {
        this.opreateUserName = opreateUserName;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public Map<Integer, List<String>> getDicExternalSystemType() {
        return dicExternalSystemType;
    }

    public void setDicExternalSystemType(Map<Integer, List<String>> dicExternalSystemType) {
        this.dicExternalSystemType = dicExternalSystemType;
    }

    public String getBusinessSourceID() {
        return businessSourceID;
    }

    public void setBusinessSourceID(String businessSourceID) {
        this.businessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public String getAppChannelId() {
        return appChannelId;
    }

    public void setAppChannelId(String appChannelId) {
        this.appChannelId = appChannelId;
    }

    public String getAppChannelName() {
        return appChannelName;
    }

    public void setAppChannelName(String appChannelName) {
        this.appChannelName = appChannelName;
    }

    public List<String> getConsumePhotoList() {
        return consumePhotoList;
    }

    public void setConsumePhotoList(List<String> consumePhotoList) {
        this.consumePhotoList = consumePhotoList;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public List<ConsumePayCModel> getConsumePay() {
        return this.consumePay;
    }

    public void setConsumePay(List<ConsumePayCModel> consumePay) {
        this.consumePay = consumePay;
    }
}
