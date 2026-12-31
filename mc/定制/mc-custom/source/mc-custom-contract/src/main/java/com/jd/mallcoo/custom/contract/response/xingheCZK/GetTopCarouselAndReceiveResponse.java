package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

import java.math.BigDecimal;
import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.util.List;

public class GetTopCarouselAndReceiveResponse {

    /**
     * 顶部轮播文案配置
     */
    @ApiModelProperty(value = "顶部轮播文案配置")
    private List<String> topCarouselConfig;

    /**
     * 转增时效全局配置
     */
    @ApiModelProperty(value = "转增时效")
    private Integer transferValidity;

    @ApiModelProperty(value = "待领取提货卡")
    private List<PresentReceiveCardInfo> infoList;

    public List<String> getTopCarouselConfig() {
        return topCarouselConfig;
    }

    public void setTopCarouselConfig(List<String> topCarouselConfig) {
        this.topCarouselConfig = topCarouselConfig;
    }

    public Integer getTransferValidity() {
        return transferValidity;
    }

    public void setTransferValidity(Integer transferValidity) {
        this.transferValidity = transferValidity;
    }

    public List<PresentReceiveCardInfo> getInfoList() {
        return infoList;
    }

    public void setInfoList(List<PresentReceiveCardInfo> infoList) {
        this.infoList = infoList;
    }

    public static class PresentReceiveCardInfo{

        @ApiModelProperty(value = "卡名称")
        private String cardName;

        @ApiModelProperty(value = "卡图标地址")
        private String cardPicUrl;

        @ApiModelProperty(value = "卡号")
        private String cardNo;

        @ApiModelProperty(value = "商户号")
        private String issuerId;

        @ApiModelProperty(value = "赠言")
        private String message;

        @ApiModelProperty(value = "赠送流水")
        private String opeTxnId;

        @ApiModelProperty(value = "操作类型")
        private String opeType;

        @ApiModelProperty(value = "赠送人custseq")
        private String operCustSeq;

        @ApiModelProperty(value = "赠送人手机号")
        private String operMobile;

        @ApiModelProperty(value = "赠送人名称")
        private String operName;

        @ApiModelProperty(value = "接收人custseq")
        private String recCustSeq;

        @ApiModelProperty(value = "接收人手机号")
        private String recMobile;

        @ApiModelProperty(value = "接收人名称")
        private String recName;

        @ApiModelProperty(value = "状态")
        private String status;

        @ApiModelProperty(value = "创建人")
        private String createUser;

        @ApiModelProperty(value = "创建时间")
        private String createTimestamp;

        @ApiModelProperty(value = "创建时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime createTime;

        @ApiModelProperty(value = "更新人")
        private String updateUser;

        @ApiModelProperty(value = "更新时间")
        private String updateTimestamp;

        @ApiModelProperty(value = "卡面值")
        private BigDecimal displayAmount;

        @ApiModelProperty(value = "赠送时效")
        private Integer transferValidity;

        @ApiModelProperty(value = "赠送截止时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime transferEndTime;

        @ApiModelProperty(value = "转增编号")
        private String recordNo;

        @ApiModelProperty(value = "状态更新时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime updateTime;

        /**
         *      * 0：等待领用/ 转赠中
         *      * 1: 已领用/ 转赠成功
         *      * 2：转赠人取消转赠
         *      * 3：拒绝领用/ 转赠失败 / 已退回
         *      * 4：超时拒绝领用/ 转赠失败 / 已退回
         */
        @ApiModelProperty(value = "转增状态")
        private Integer presentStatus;

        public Integer getPresentStatus() {
            return presentStatus;
        }

        public void setPresentStatus(Integer presentStatus) {
            this.presentStatus = presentStatus;
        }

        public String getRecordNo() {
            return recordNo;
        }

        public void setRecordNo(String recordNo) {
            this.recordNo = recordNo;
        }

        public LocalDateTime getUpdateTime() {
            return updateTime;
        }

        public void setUpdateTime(LocalDateTime updateTime) {
            this.updateTime = updateTime;
        }

        public Integer getTransferValidity() {
            return transferValidity;
        }

        public void setTransferValidity(Integer transferValidity) {
            this.transferValidity = transferValidity;
        }

        public LocalDateTime getTransferEndTime() {
            return transferEndTime;
        }

        public void setTransferEndTime(LocalDateTime transferEndTime) {
            this.transferEndTime = transferEndTime;
        }

        public BigDecimal getDisplayAmount() {
            return displayAmount;
        }

        public void setDisplayAmount(BigDecimal displayAmount) {
            this.displayAmount = displayAmount;
        }

        public String getCardName() {
            return cardName;
        }

        public void setCardName(String cardName) {
            this.cardName = cardName;
        }

        public String getCardPicUrl() {
            return cardPicUrl;
        }

        public void setCardPicUrl(String cardPicUrl) {
            this.cardPicUrl = cardPicUrl;
        }

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public String getIssuerId() {
            return issuerId;
        }

        public void setIssuerId(String issuerId) {
            this.issuerId = issuerId;
        }

        public String getMessage() {
            return message;
        }

        public void setMessage(String message) {
            this.message = message;
        }

        public String getOpeTxnId() {
            return opeTxnId;
        }

        public void setOpeTxnId(String opeTxnId) {
            this.opeTxnId = opeTxnId;
        }

        public String getOpeType() {
            return opeType;
        }

        public void setOpeType(String opeType) {
            this.opeType = opeType;
        }

        public String getOperCustSeq() {
            return operCustSeq;
        }

        public void setOperCustSeq(String operCustSeq) {
            this.operCustSeq = operCustSeq;
        }

        public String getOperMobile() {
            return operMobile;
        }

        public void setOperMobile(String operMobile) {
            this.operMobile = operMobile;
        }

        public String getOperName() {
            return operName;
        }

        public void setOperName(String operName) {
            this.operName = operName;
        }

        public String getRecCustSeq() {
            return recCustSeq;
        }

        public void setRecCustSeq(String recCustSeq) {
            this.recCustSeq = recCustSeq;
        }

        public String getRecMobile() {
            return recMobile;
        }

        public void setRecMobile(String recMobile) {
            this.recMobile = recMobile;
        }

        public String getRecName() {
            return recName;
        }

        public void setRecName(String recName) {
            this.recName = recName;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }

        public String getCreateUser() {
            return createUser;
        }

        public void setCreateUser(String createUser) {
            this.createUser = createUser;
        }

        public String getCreateTimestamp() {
            return createTimestamp;
        }

        public void setCreateTimestamp(String createTimestamp) {
            if(StringUtils.isNotEmpty(createTimestamp)){
                try {
                    Long timestampLong = Long.parseLong(createTimestamp);
                    this.createTime = LocalDateTime.ofInstant(Instant.ofEpochMilli(timestampLong), ZoneId.systemDefault());
                }catch (Exception exception){
                }
            }
            this.createTimestamp = createTimestamp;
        }

        public String getUpdateUser() {
            return updateUser;
        }

        public void setUpdateUser(String updateUser) {
            this.updateUser = updateUser;
        }

        public String getUpdateTimestamp() {
            return updateTimestamp;
        }

        public void setUpdateTimestamp(String updateTimestamp) {
            this.updateTimestamp = updateTimestamp;
        }

        public LocalDateTime getCreateTime() {
            return createTime;
        }

        public void setCreateTime(LocalDateTime createTime) {
            this.createTime = createTime;
        }
    }

}
