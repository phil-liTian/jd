package com.jd.mallcoo.custom.mp.contract.dto.yishidan;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalTime;
import java.util.List;

/**
 * 天津伊势丹停车权益配置DTO
 */
public class MemberLevelBenefitDTO {

        /**
         * 卡类型ID
         */
        @ApiModelProperty(value = "卡类型ID")
        private Long cardTypeID;

        /**
         * 卡等级
         */
        @ApiModelProperty(value = "卡等级")
        private Integer cardLevel;

        /**
         * 卡标题
         */
        @ApiModelProperty(value = "卡标题")
        private String cardTitle;

        /**
         * 每日可用份数
         */
        @ApiModelProperty(value = "每日可用份数")
        private Integer dailyQuota;

        /**
         * 每份优惠金额
         */
        @ApiModelProperty(value = "每份优惠金额")
        private BigDecimal discountAmount;

        /**
         * 是否启用
         */
        @ApiModelProperty(value = "是否启用")
        private Boolean isEnabled;

        public Long getCardTypeID() {
            return cardTypeID;
        }

        public void setCardTypeID(Long cardTypeID) {
            this.cardTypeID = cardTypeID;
        }

        public Integer getCardLevel() {
            return cardLevel;
        }

        public void setCardLevel(Integer cardLevel) {
            this.cardLevel = cardLevel;
        }

        public String getCardTitle() {
            return cardTitle;
        }

        public void setCardTitle(String cardTitle) {
            this.cardTitle = cardTitle;
        }

        public Integer getDailyQuota() {
            return dailyQuota;
        }

        public void setDailyQuota(Integer dailyQuota) {
            this.dailyQuota = dailyQuota;
        }

        public BigDecimal getDiscountAmount() {
            return discountAmount;
        }

        public void setDiscountAmount(BigDecimal discountAmount) {
            this.discountAmount = discountAmount;
        }

        public Boolean getEnabled() {
            return isEnabled;
        }

        public void setEnabled(Boolean enabled) {
            isEnabled = enabled;
        }
}
