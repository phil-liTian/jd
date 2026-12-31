package com.jd.mallcoo.custom.pojo.mongo.custom.cddyc;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "SalesDataSyncLog")
public class SalesDataSyncLog extends BaseMallIdEntity {


    /// <summary>
    /// 商户ID
    /// </summary>
    @Field("ShopID")
    private Long shopID;

    /// <summary>
    /// 同步成功/失败
    /// </summary>
    @Field("syncResult")
    private Boolean syncResult;

    /// <summary>
    /// 同步时间
    /// </summary>
    @Field("SyncTime")
    private LocalDateTime syncTime;

    /// <summary>
    /// 订单号
    /// </summary>
    @Field("OrderID")
    private Long orderID;

    /// <summary>
    /// 订单号
    /// </summary>
    @Field("OrderNo")
    private String orderNo;

    /// <summary>
    /// 交易时间
    /// </summary>
    @Field("TradeTime")
    private String tradeTime;

    /// <summary>
    /// 同步失败原因
    /// </summary>
    @Field("ErrLog")
    private String errLog;

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public Boolean getSyncResult() {
        return syncResult;
    }

    public void setSyncResult(Boolean syncResult) {
        this.syncResult = syncResult;
    }

    public LocalDateTime getSyncTime() {
        return syncTime;
    }

    public void setSyncTime(LocalDateTime syncTime) {
        this.syncTime = syncTime;
    }

    public Long getOrderID() {
        return orderID;
    }

    public void setOrderID(Long orderID) {
        this.orderID = orderID;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(String tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getErrLog() {
        return errLog;
    }

    public void setErrLog(String errLog) {
        this.errLog = errLog;
    }
}
