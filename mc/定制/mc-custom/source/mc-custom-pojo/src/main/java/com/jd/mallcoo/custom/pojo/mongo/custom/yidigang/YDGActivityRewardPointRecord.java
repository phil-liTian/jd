package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 颐堤港 活动售票奖励积分
 */
@Document(collection = "YDGActivityRewardPointRecord")
public class YDGActivityRewardPointRecord extends BaseIDEntity {

    /**
     * 购票活动订单ID
     */
    @Field(value = "TicketOrderID")
    private String ticketOrderID;

    /**
     * 报名活动订单ID
     */
    @Field(value = "SignOrderID")
    private String signOrderID;


    /**
     * 报名活动 场次
     */
    @Field(value = "SignID")
    private String signID;

    /**
     * 活动ID == 售票活动ID
     */
    @Field(value = "PromotionID")
    private long promotionID;

    /**
     * 活动ID == 售票活动ID
     */
    @Field(value = "SignPromotionID")
    private long signPromotionID;

    /// <summary>
    /// 用户ID
    /// </summary>
    @Field(value = "UserID")
    private long userID;

    /// <summary>
    /// 购买?份
    /// </summary>
    @Field(value = "SignedCount")
    private int signedCount;

    /**
     * 赠送 积分 改：实付金额
     */
    @Field(value = "Bonus")
    private Double bonus;

    /**
     * null, 无需奖励
     * -3:回退积分失败
     * -2:奖励积分超时
     * -1:奖励积分失败
     * 0:待奖励
     * 1:奖励积分成功
     * 2:回退积分成功
     * 积分增减状态
     */
    @Field(value = "PointStatus")
    private Integer pointStatus;

    /**
     * 积分回滚时间
     */
    @Field(value = "ReturnTime")
    private LocalDateTime returnTime;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog>  logs;

    /**
     * 记录 活动订单编号
     */
    @Field(value = "RefID")
    private String refID;

    /**
     * 消费积分记录 交易ID
     */
    @Field(value = "TradeNo")
    private String tradeNo;

    /**
     * 赠送积分的虚拟商户
     */
    @Field(value = "ShopCode")
    private String shopCode;

    @Field(value = "ShopID")
    private Long shopID;


    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public long getSignPromotionID() {
        return signPromotionID;
    }

    public void setSignPromotionID(long signPromotionID) {
        this.signPromotionID = signPromotionID;
    }

    public String getTicketOrderID() {
        return ticketOrderID;
    }

    public void setTicketOrderID(String ticketOrderID) {
        this.ticketOrderID = ticketOrderID;
    }

    public String getSignOrderID() {
        return signOrderID;
    }

    public void setSignOrderID(String signOrderID) {
        this.signOrderID = signOrderID;
    }

    public long getPromotionID() {
        return promotionID;
    }

    public void setPromotionID(long promotionID) {
        this.promotionID = promotionID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public int getSignedCount() {
        return signedCount;
    }

    public void setSignedCount(int signedCount) {
        this.signedCount = signedCount;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public Integer getPointStatus() {
        return pointStatus;
    }

    public void setPointStatus(Integer pointStatus) {
        this.pointStatus = pointStatus;
    }

    public LocalDateTime getReturnTime() {
        return returnTime;
    }

    public void setReturnTime(LocalDateTime returnTime) {
        this.returnTime = returnTime;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public String getSignID() {
        return signID;
    }

    public void setSignID(String signID) {
        this.signID = signID;
    }
}
