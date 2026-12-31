package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class GetCardPresentRecordResponse {

    @ApiModelProperty(value = "卡名称")
    private String cardName;

    @ApiModelProperty(value = "卡样图片地址")
    private String cardImage;

    @ApiModelProperty(value = "卡样详情图片地址")
    private String cardDetailImage;

    @ApiModelProperty(value = "转赠金额")
    private BigDecimal displayAmount;

    @ApiModelProperty(value = "赠送人手机号")
    private String mobile;

    @ApiModelProperty(value = "赠送人姓名")
    private String userName;

    @ApiModelProperty(value = "受赠人手机号")
    private String recMobile;

    @ApiModelProperty(value = "受领人/接收方 名称")
    private String recUserName;

    @ApiModelProperty(value = "赠言")
    private String message;

    @ApiModelProperty(value = "赠送时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    @ApiModelProperty(value = "转赠时效全局配置")
    private Integer transferValidity;

    @ApiModelProperty(value = "赠送截止时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime transferEndTime;

    @ApiModelProperty(value = "转增编号")
    private String recordNo;

    /**
     *      * 0：等待领用/ 转赠中
     *      * 1: 已领用/ 转赠成功
     *      * 2：转赠人取消转赠
     *      * 3：拒绝领用/ 转赠失败 / 已退回
     *      * 4：超时拒绝领用/ 转赠失败 / 已退回
     */
    @ApiModelProperty(value = "转增状态")
    private Integer status;

    @ApiModelProperty(value = "状态更新时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime updateTime;


    public String getRecUserName() {
        return recUserName;
    }

    public void setRecUserName(String recUserName) {
        this.recUserName = recUserName;
    }

    public String getCardImage() {
        return cardImage;
    }

    public void setCardImage(String cardImage) {
        this.cardImage = cardImage;
    }

    public String getCardDetailImage() {
        return cardDetailImage;
    }

    public void setCardDetailImage(String cardDetailImage) {
        this.cardDetailImage = cardDetailImage;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getTransferEndTime() {
        return transferEndTime;
    }

    public void setTransferEndTime(LocalDateTime transferEndTime) {
        this.transferEndTime = transferEndTime;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getTransferValidity() {
        return transferValidity;
    }

    public void setTransferValidity(Integer transferValidity) {
        this.transferValidity = transferValidity;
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

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
