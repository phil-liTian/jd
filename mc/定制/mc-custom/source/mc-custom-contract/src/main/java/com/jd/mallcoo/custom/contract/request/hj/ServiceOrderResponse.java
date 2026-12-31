package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class ServiceOrderResponse {

    /**
     * 主键
     */
    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private long id;

    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号",name="OrderNo")
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 配置类型 ServiceTypeEnum
     */
    @ApiModelProperty(value = "服务类型",name="Type")
    @JsonProperty("Type")
    private Integer type;

    /**
     * 记录创建时间
     */
    @ApiModelProperty(value = "创建时间", name ="CreateTime")
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    //region 物品租借、礼品包装
    @ApiModelProperty(value = "过期时间", name ="ExpireTime")
    @JsonProperty("ExpireTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime expireTime;
    /**
     * 支付金额
     */
    private Double payAmount;

    /**
     * 支付积分
     */
    private Double payBonus;

    /**
     * 支付类型 ServicePayTypeEnum- 1:钱、2:积分
     */
    private Integer payType;

    private String itemName;

    /**
     * 支付状态 ServiceOrderPayStatusEnum
     */
    private Integer orderStatus;

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public Double getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(Double payAmount) {
        this.payAmount = payAmount;
    }

    public Double getPayBonus() {
        return payBonus;
    }

    public void setPayBonus(Double payBonus) {
        this.payBonus = payBonus;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }


    public String getItemName() {
        return itemName;
    }

    public void setItemName(String itemName) {
        this.itemName = itemName;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    //endregion


    //region 广播服务
    @ApiModelProperty(value = "审核状态(-1:审核驳回,0：无意义,1：待审核,2：审核通过)",name="AuditStatus")
    @JsonProperty("AuditStatus")
    private  int auditStatus;

    @ApiModelProperty(value = "广播状态（-1：取消广播，0：无意义，1：待广播，2：已广播）",name="BroadcastStatus")
    @JsonProperty("BroadcastStatus")
    private  int broadcastStatus;

    public int getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(int auditStatus) {
        this.auditStatus = auditStatus;
    }

    public int getBroadcastStatus() {
        return broadcastStatus;
    }

    public void setBroadcastStatus(int broadcastStatus) {
        this.broadcastStatus = broadcastStatus;
    }

    //endregion


    //region 失物招领服务
    @ApiModelProperty(value = "失物状态( -1:未找到,0：无意义,1:已找到)",name="LostArticleStatus")
    @JsonProperty("LostArticleStatus")
    private  int lostArticleStatus;

    public int getLostArticleStatus() {
        return lostArticleStatus;
    }

    public void setLostArticleStatus(int lostArticleStatus) {
        this.lostArticleStatus = lostArticleStatus;
    }
//endregion



    //region 活动排队订单

    @ApiModelProperty(value = "排队状态")
    private Integer queueStatus;

    @ApiModelProperty(value = "活动标题")
    private String activityTitle;

    @ApiModelProperty(value = "排队号码")
    private String signNo;

    @ApiModelProperty(value = "等位人数")
    private long waitCount;

    @ApiModelProperty(value = "等位时长")
    private long waitTime;

    @ApiModelProperty(value = "排队时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime queueTime;

    public long getWaitTime() {
        return waitTime;
    }

    public void setWaitTime(long waitTime) {
        this.waitTime = waitTime;
    }

    public Integer getQueueStatus() {
        return queueStatus;
    }

    public void setQueueStatus(Integer queueStatus) {
        this.queueStatus = queueStatus;
    }

    public String getActivityTitle() {
        return activityTitle;
    }

    public void setActivityTitle(String activityTitle) {
        this.activityTitle = activityTitle;
    }

    public String getSignNo() {
        return signNo;
    }

    public void setSignNo(String signNo) {
        this.signNo = signNo;
    }


    public long getWaitCount() {
        return waitCount;
    }

    public void setWaitCount(long waitCount) {
        this.waitCount = waitCount;
    }

    public LocalDateTime getQueueTime() {
        return queueTime;
    }

    public void setQueueTime(LocalDateTime queueTime) {
        this.queueTime = queueTime;
    }

    //endregion




}
