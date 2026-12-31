package com.jd.mallcoo.custom.contract.response.xingheCZK;

import java.util.List;

/**
 * 直接返回 json 卡内容，不是全部json 不用继承
 */
public class QryBindCardListRes {
    /**
     * 卡信息列表
     */
    private List<CardExtInfo> cardExtInfo;

    /**
     * 总金额
     */
    private String totalAmount;

    public List<CardExtInfo> getCardExtInfo() {
        return cardExtInfo;
    }

    public void setCardExtInfo(List<CardExtInfo> cardExtInfo) {
        this.cardExtInfo = cardExtInfo;
    }

    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public static class CardExtInfo {
        /**
         * 钱包类型
         */
        private String bindType;

        /**
         * 卡账目
         */
        private String cardBalance;

        /**
         * 失效日期
         */
        private String cardExpiredDate;

        /**
         * 级别
         */
        private String cardLever;

        /**
         * 卡名称
         */
        private String cardName;

        /**
         * 卡号
         */
        private String cardNo;

        /**
         * 图片URL
         */
        private String cardPicUrl;

        /**
         * 受理城市代码
         */
        private String cityCode;

        /**
         * 冻结挂失状态
         */
        private String hotReason;

        /**
         * 状态
         */
        private String status;

        /**
         * 是否是虚拟卡
         */
        private String isVirtualCard;

        /**
         * 是否可受理
         */
        private String isCanAcceptance;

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

        public String getIsCanAcceptance() {
            return isCanAcceptance;
        }

        public void setIsCanAcceptance(String isCanAcceptance) {
            this.isCanAcceptance = isCanAcceptance;
        }
    }
}
