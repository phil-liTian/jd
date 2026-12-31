package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 星河 卡 转增记录
 */
@Document(collection = "XHStoredCardPresentRecord")
public class XHStoredCardPresentRecord extends BaseIDEntity {

    /**
     * 业务编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * 转增卡号
     */
    @Field(value = "StoreCardNo")
    private String storeCardNo;

    /**
     * 卡名称
     */
    @Field(value = "CardName")
    private String cardName;

    /**
     * 提货卡活动 ID
     */
    @Field(value = "CardActivityID")
    private long cardActivityID;


    /**
     * 转赠金额
     */
    @Field(value = "DisplayAmount")
    private BigDecimal displayAmount;

    /**
     * 受赠人手机号
     */
    @Field(value = "RecMobile")
    private String recMobile;

    /**
     * 受赠人UserID
     */
    @Field(value = "RecUserID")
    private long recUserID;

    /**
     * 受领人/接收方 名称
     */
    @Field(value = "RecUserName")
    private String recUserName;

    /**
     * 赠言
     */
    @Field(value = "Message")
    private String message;

    /**
     * 提货卡类型
     * 0：主卡充值
     * 1：COCO提货卡
     * 2：品类提货卡
     */
    @Field(value = "CardType")
    private Integer cardType;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 转赠人 名称
     */
    @Field(value = "UserName")
    private String userName;

    /**
     * 会员手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 领用状态 Y/领用老卡， O/领用换新卡，N/谢绝领用
     * 0：等待领用/ 转赠中
     * 1: 已领用/ 转赠成功
     * 2：转赠人取消转赠
     * 3：拒绝领用/ 转赠失败 / 已退回
     * 4：超时拒绝领用/ 转赠失败 / 已退回
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog> logs;

    /**
     * 转增时效全局配置 默认 24小时
     */
    @Field(value = "TransferValidity")
    private Integer transferValidity = 24;

    @Field(value = "TransferEndTime")
    private LocalDateTime transferEndTime;

    public LocalDateTime getTransferEndTime() {
        return transferEndTime;
    }

    public void setTransferEndTime(LocalDateTime transferEndTime) {
        this.transferEndTime = transferEndTime;
    }


    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public BigDecimal getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(BigDecimal displayAmount) {
        this.displayAmount = displayAmount;
    }

    public String getRecMobile() {
        return recMobile;
    }

    public void setRecMobile(String recMobile) {
        this.recMobile = recMobile;
    }

    public long getRecUserID() {
        return recUserID;
    }

    public void setRecUserID(long recUserID) {
        this.recUserID = recUserID;
    }

    public String getRecUserName() {
        return recUserName;
    }

    public void setRecUserName(String recUserName) {
        this.recUserName = recUserName;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public Integer getTransferValidity() {
        return transferValidity;
    }

    public void setTransferValidity(Integer transferValidity) {
        this.transferValidity = transferValidity;
    }

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }
}
