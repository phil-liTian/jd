package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

import java.time.YearMonth;
import java.util.List;

public class GetMyCardBagResponse {

    @ApiModelProperty(value = "总余额")
    private String totalAmount;

    @ApiModelProperty(value = "卡信息")
    private List<StoredCardModel> cardExtInfo;

    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public List<StoredCardModel> getCardExtInfo() {
        return cardExtInfo;
    }

    public void setCardExtInfo(List<StoredCardModel> cardExtInfo) {
        this.cardExtInfo = cardExtInfo;
    }

    public static class StoredCardModel {

        @ApiModelProperty(value = "钱包类型")
        private String bindType;

        @ApiModelProperty(value = "卡余额")
        private String cardBalance;

        @ApiModelProperty(value = "失效日期")
        private String cardExpiredDate;
        @ApiModelProperty(value = "失效日期")
        private String cardExpiredDateStr;

        @ApiModelProperty(value = "级别")
        private String cardLever;

        @ApiModelProperty(value = "卡名称")
        private String cardName;

        @ApiModelProperty(value = "卡号")
        private String cardNo;

        @ApiModelProperty(value = "图片url")
        private String cardPicUrl;

        @ApiModelProperty(value = "受理城市代码")
        private String cityCode;

        @ApiModelProperty(value = "冻结挂失状态")
        private String hotReason;

        @ApiModelProperty(value = "状态")
        private String status;

        @ApiModelProperty(value = "是否是虚拟卡")
        private String isVirtualCard;

        @ApiModelProperty(value = "卡状态")
        private String typeString;


        @ApiModelProperty(value = "是否可赠送")
        private boolean hasPresent;

        @ApiModelProperty(value = "卡BIN")
        private String cardBin;

        @ApiModelProperty(value = "提货卡活动ID")
        private Long cardActivityID;

        @ApiModelProperty(value = "卡样图片地址")
        private String cardImage;

        @ApiModelProperty(value = "卡样详情图片地址")
        private String cardDetailImage;


        //region 新增配置
        @ApiModelProperty(value = "标签名称")
        private String tagName;

        @ApiModelProperty(value = "起售数量")
        private Integer startingQuantity;
        //endregion


        public String getTagName() {
            return tagName;
        }

        public void setTagName(String tagName) {
            this.tagName = tagName;
        }

        public Integer getStartingQuantity() {
            return startingQuantity;
        }

        public void setStartingQuantity(Integer startingQuantity) {
            this.startingQuantity = startingQuantity;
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

        public Long getCardActivityID() {
            return cardActivityID;
        }

        public void setCardActivityID(Long cardActivityID) {
            this.cardActivityID = cardActivityID;
        }

        public String getCardBin() {
            return cardBin;
        }

        public void setCardBin(String cardBin) {
            this.cardBin = cardBin;
        }

        public String getTypeString() {
            return typeString;
        }

        public void setTypeString(String typeString) {
            this.typeString = typeString;
        }

        public String getBindType() {
            return bindType;
        }

        public void setBindType(String bindType) {
            this.bindType = bindType;
        }

        public String getCardBalance() {
            return cardBalance;
        }

        public void setCardBalance(String cardBalance) {
            this.cardBalance = cardBalance;
        }

        public String getCardExpiredDate() {
            return cardExpiredDate;
        }

        public void setCardExpiredDate(String cardExpiredDate) {
            this.cardExpiredDate = cardExpiredDate;
            if(StringUtils.isNotEmpty(cardExpiredDate) && cardExpiredDate.length() == 4){
                String year = "20" + cardExpiredDate.substring(0, 2);
                String month = cardExpiredDate.substring(2, 4);
                YearMonth yearMonthObject = YearMonth.of(Integer.parseInt(year), Integer.parseInt(month));
                int daysInMonth = yearMonthObject.lengthOfMonth(); // This will give the total number of days in the month
                String date = year + "年" + month + "月" + daysInMonth + "号";
                this.cardExpiredDateStr = date;
            }
        }

        public String getCardExpiredDateStr() {
            return cardExpiredDateStr;
        }

        public void setCardExpiredDateStr(String cardExpiredDateStr) {
            this.cardExpiredDateStr = cardExpiredDateStr;
        }

        public String getCardLever() {
            return cardLever;
        }

        public void setCardLever(String cardLever) {
            this.cardLever = cardLever;
        }

        public String getCardName() {
            return cardName;
        }

        public void setCardName(String cardName) {
            this.cardName = cardName;
        }

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public String getCardPicUrl() {
            return cardPicUrl;
        }

        public void setCardPicUrl(String cardPicUrl) {
            this.cardPicUrl = cardPicUrl;
        }

        public String getCityCode() {
            return cityCode;
        }

        public void setCityCode(String cityCode) {
            this.cityCode = cityCode;
        }

        public String getHotReason() {
            return hotReason;
        }

        public void setHotReason(String hotReason) {
            this.hotReason = hotReason;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }

        public String getIsVirtualCard() {
            return isVirtualCard;
        }

        public void setIsVirtualCard(String isVirtualCard) {
            this.isVirtualCard = isVirtualCard;
        }

        public boolean isHasPresent() {
            return hasPresent;
        }

        public void setHasPresent(boolean hasPresent) {
            this.hasPresent = hasPresent;
        }
    }
}
