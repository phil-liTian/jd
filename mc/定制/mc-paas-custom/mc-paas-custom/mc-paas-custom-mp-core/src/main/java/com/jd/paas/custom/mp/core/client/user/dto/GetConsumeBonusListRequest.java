package com.jd.paas.custom.mp.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-13
 */
public class GetConsumeBonusListRequest {

    /**
     * ID集合
     */
    @JsonProperty("IDList")
    private List<Long> IDList;

    /**
     * 项目id
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 用户id
     */
    @JsonProperty("UserID")
    private long userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String Mobile;

    /**
     * 交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 交易流水号
     */
    @JsonProperty("TradeNo")
    private String tradeNo;

    /**
     * 开始时间
     */
    @JsonProperty(value = "ConsumeStartTime")
    @ApiModelProperty(value = "开始时间", name = "ConsumeStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumeStartTime;
    /**
     * 结束时间
     */
    @JsonProperty(value = "ConsumeEndTime")
    @ApiModelProperty(value = "结束时间", name = "ConsumeEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime consumeEndTime;

    /**
     * 积分渠道
     */
    @JsonProperty(value = "积分渠道")
    private List<Integer> ConsBonusOriginList;

    /**
     * 一页的数量
     */
    @JsonProperty("PageSize")
    private int pageSize;

    /**
     * 分页记录ID（现在只支持”下一页“分页形式，第一页传0，获取下一页时传入该值）
     */
    @JsonProperty("PagingID")
    private int pagingId;

    /**
     * 商户id
     */
    @JsonProperty("ShopID")
    private Long shopID;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public LocalDateTime getConsumeStartTime() {
        return consumeStartTime;
    }

    public void setConsumeStartTime(LocalDateTime consumeStartTime) {
        this.consumeStartTime = consumeStartTime;
    }

    public LocalDateTime getConsumeEndTime() {
        return consumeEndTime;
    }

    public void setConsumeEndTime(LocalDateTime consumeEndTime) {
        this.consumeEndTime = consumeEndTime;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public int getPagingId() {
        return pagingId;
    }

    public void setPagingId(int pagingId) {
        this.pagingId = pagingId;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public List<Long> getIDList() {
        return IDList;
    }

    public void setIDList(List<Long> IDList) {
        this.IDList = IDList;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public List<Integer> getConsBonusOriginList() {
        return ConsBonusOriginList;
    }

    public void setConsBonusOriginList(List<Integer> consBonusOriginList) {
        ConsBonusOriginList = consBonusOriginList;
    }
}
