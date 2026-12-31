package com.jd.mallcoo.custom.core.client.consume.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 拍照申请记录模型
 *
 * @author system
 * @date 2025-12-18
 */
public class PosTicketBonusModel {
    
    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称", name = "shopName")
    @JsonProperty("ShopName")
    private String shopName;
    
    /**
     * 退货历史记录列表
     */
    @ApiModelProperty(value = "退货历史记录列表", name = "returnHistoryList")
    @JsonProperty("ReturnHistoryList")
    private List<PosTicketReturnHistoryModel> returnHistoryList;
    
    /**
     * 记录ID
     */
    @ApiModelProperty(value = "记录ID", name = "id")
    @JsonProperty("ID")
    private Long id;
    
    /**
     * 拍照票据照片
     */
    @ApiModelProperty(value = "拍照票据照片", name = "posTicketPhoto")
    @JsonProperty("PosTicketPhoto")
    private String posTicketPhoto;
    
    /**
     * 拍照票据照片列表
     */
    @ApiModelProperty(value = "拍照票据照片列表", name = "posTicketPhotoList")
    @JsonProperty("PosTicketPhotoList")
    private List<String> posTicketPhotoList;
    
    /**
     * 金额
     */
    @ApiModelProperty(value = "金额", name = "amount")
    @JsonProperty("Amount")
    private Double amount;
    
    /**
     * 积分
     */
    @ApiModelProperty(value = "积分", name = "bonus")
    @JsonProperty("Bonus")
    private Double bonus;
    
    /**
     * 创建时间
     */
    @ApiModelProperty(value = "创建时间", name = "createTime")
    @JsonProperty("CreateTime")
    private String createTime;
    
    /**
     * 状态
     */
    @ApiModelProperty(value = "状态", name = "status")
    @JsonProperty("Status")
    private Integer status;
    
    /**
     * 审批时间
     */
    @ApiModelProperty(value = "审批时间", name = "approvedTime")
    @JsonProperty("ApprovedTime")
    private String approvedTime;

    /**
     * 交易时间
     */
    @ApiModelProperty(value = "交易时间", name = "tradeTime")
    @JsonProperty("TradeTime")
    private String tradeTime;


    
    /**
     * 是否仅标记
     */
    @ApiModelProperty(value = "是否仅标记", name = "isOnlyMark")
    @JsonProperty("IsOnlyMark")
    private Boolean isOnlyMark;

    @JsonProperty("Desc")
    private String desc;
    @JsonProperty("OpDesc")
    private String opDesc;

    @JsonProperty("Reason")
    private String reason;

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getOpDesc() {
        return opDesc;
    }

    public void setOpDesc(String opDesc) {
        this.opDesc = opDesc;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public List<PosTicketReturnHistoryModel> getReturnHistoryList() {
        return returnHistoryList;
    }

    public void setReturnHistoryList(List<PosTicketReturnHistoryModel> returnHistoryList) {
        this.returnHistoryList = returnHistoryList;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getPosTicketPhoto() {
        return posTicketPhoto;
    }

    public void setPosTicketPhoto(String posTicketPhoto) {
        this.posTicketPhoto = posTicketPhoto;
    }

    public List<String> getPosTicketPhotoList() {
        return posTicketPhotoList;
    }

    public void setPosTicketPhotoList(List<String> posTicketPhotoList) {
        this.posTicketPhotoList = posTicketPhotoList;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getApprovedTime() {
        return approvedTime;
    }

    public void setApprovedTime(String approvedTime) {
        this.approvedTime = approvedTime;
    }

    public Boolean getIsOnlyMark() {
        return isOnlyMark;
    }

    public void setIsOnlyMark(Boolean isOnlyMark) {
        this.isOnlyMark = isOnlyMark;
    }

    public String getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(String tradeTime) {
        this.tradeTime = tradeTime;
    }
}