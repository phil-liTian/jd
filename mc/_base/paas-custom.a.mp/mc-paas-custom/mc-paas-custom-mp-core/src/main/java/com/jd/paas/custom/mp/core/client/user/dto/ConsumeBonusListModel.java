package com.jd.paas.custom.mp.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-13
 */
public class ConsumeBonusListModel {
    /**
     * 数量
     */
    @JsonProperty("Count")
    private long count;

    /**
     * 分页记录ID（现在只支持”下一页“分页形式，第一页传0，获取下一页时传入该值）
     */
    @JsonProperty("PagingID")
    private long pagingId;

    /**
     * 消费详情
     */
    @JsonProperty("ConsBonusDetailList")
    private List<ConsBonusDetailModel> consBonusDetailList;

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }

    public long getPagingId() {
        return pagingId;
    }

    public void setPagingId(long pagingId) {
        this.pagingId = pagingId;
    }

    public List<ConsBonusDetailModel> getConsBonusDetailList() {
        return consBonusDetailList;
    }

    public void setConsBonusDetailList(List<ConsBonusDetailModel> consBonusDetailList) {
        this.consBonusDetailList = consBonusDetailList;
    }

    public static class ConsBonusDetailModel {
        /**
         * 主键ID
         */
        private Long id;
        /**
         * 交易编号
         */
        private String tradeID;
        private Long mallID;
        /**
         * 商家ID
         */
        private Long shopID;
        /**
         * 商户外部ID
         */
        private String shopCode;
        /**
         * 手机号
         */
        private String mobile;
        /**
         * 卡号
         */
        private String cardNo;
        /**
         * 交易单号
         */
        private String tradeNo;
        /**
         * 交易流水号
         */
        private String tradeSerialNo;

        /**
         * 交易时间
         */
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime tradeTime;


        /**
         * 交易时间
         */
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime CreateTime;

        /**
         * 积分来源
         */
        private int ConsBonusOrigin;

        /**
         * 消费金额
         */
        private double amount;
        /**
         * 消费积分
         */
        private double bonus;
        /**
         * 当前可退金额
         */
        private double realAmount;
        /**
         * 商户名称
         */
        private String shopName;
        /**
         * 一级业态ID
         */
        private int commercialTypeID;
        /**
         * 一级业态名称
         */
        private String commercialTypeName;

        /**
         * 二级业态ID
         */
        private int SubCommercialTypeID;
        /**
         * 二级业态名称
         */
        private String SubCommercialTypeName;

        /**
         * 退单状态 1:未退单 2:退单中 3:退单完成
         */
        private Integer ConsRefundType;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getTradeID() {
            return tradeID;
        }

        public void setTradeID(String tradeID) {
            this.tradeID = tradeID;
        }

        public Long getMallID() {
            return mallID;
        }

        public void setMallID(Long mallID) {
            this.mallID = mallID;
        }

        public Long getShopID() {
            return shopID;
        }

        public void setShopID(Long shopID) {
            this.shopID = shopID;
        }

        public String getShopCode() {
            return shopCode;
        }

        public void setShopCode(String shopCode) {
            this.shopCode = shopCode;
        }

        public String getMobile() {
            return mobile;
        }

        public void setMobile(String mobile) {
            this.mobile = mobile;
        }

        public String getTradeNo() {
            return tradeNo;
        }

        public void setTradeNo(String tradeNo) {
            this.tradeNo = tradeNo;
        }

        public String getTradeSerialNo() {
            return tradeSerialNo;
        }

        public void setTradeSerialNo(String tradeSerialNo) {
            this.tradeSerialNo = tradeSerialNo;
        }

        public LocalDateTime getTradeTime() {
            return tradeTime;
        }

        public void setTradeTime(LocalDateTime tradeTime) {
            this.tradeTime = tradeTime;
        }

        public double getAmount() {
            return amount;
        }

        public void setAmount(double amount) {
            this.amount = amount;
        }

        public double getBonus() {
            return bonus;
        }

        public void setBonus(double bonus) {
            this.bonus = bonus;
        }

        public double getRealAmount() {
            return realAmount;
        }

        public void setRealAmount(double realAmount) {
            this.realAmount = realAmount;
        }

        public String getShopName() {
            return shopName;
        }

        public void setShopName(String shopName) {
            this.shopName = shopName;
        }

        public int getCommercialTypeID() {
            return commercialTypeID;
        }

        public void setCommercialTypeID(int commercialTypeID) {
            this.commercialTypeID = commercialTypeID;
        }

        public String getCommercialTypeName() {
            return commercialTypeName;
        }

        public void setCommercialTypeName(String commercialTypeName) {
            this.commercialTypeName = commercialTypeName;
        }

        public int getSubCommercialTypeID() {
            return SubCommercialTypeID;
        }

        public void setSubCommercialTypeID(int subCommercialTypeID) {
            SubCommercialTypeID = subCommercialTypeID;
        }

        public String getSubCommercialTypeName() {
            return SubCommercialTypeName;
        }

        public void setSubCommercialTypeName(String subCommercialTypeName) {
            SubCommercialTypeName = subCommercialTypeName;
        }

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public Integer getConsRefundType() {
            return ConsRefundType;
        }

        public void setConsRefundType(Integer consRefundType) {
            ConsRefundType = consRefundType;
        }

        public LocalDateTime getCreateTime() {
            return CreateTime;
        }

        public void setCreateTime(LocalDateTime createTime) {
            CreateTime = createTime;
        }

        public int getConsBonusOrigin() {
            return ConsBonusOrigin;
        }

        public void setConsBonusOrigin(int consBonusOrigin) {
            ConsBonusOrigin = consBonusOrigin;
        }
    }
}
