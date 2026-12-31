package com.jd.mallcoo.custom.contract.base;

import java.time.LocalDateTime;
import java.util.List;

public class QrCodeBonusParam {

    /**
     * 店铺号
     **/
    public String ShopCode;

    /**
     * 商户ID
     **/
    public Long ShopID;
    /**
     * 店铺名称
     **/
    public String ShopName;

    /**
     * 消费金额
     **/
    public Double Amount;

    /**
     * 交易时间
     **/
    public LocalDateTime TranslateTime;

    /**
     * 流水号
     **/
    public String SerialNo;

    /**
     * Pos机器号
     **/
    public String PosNo;

    /**
     * 其他字段 格式字符串逗号分隔
     **/
    public String Other;

    /**
     * 备注
     **/
    public String Remark;

    /**
     * 备注1
     **/
    public String Remark1;

    /**
     * 查询信息
     **/
    public String Query;

    /**
     * 查询类型
     **/
    public Integer QueryType;

    /**
     * 查询会员方式
     **/
    public QueryMode QueryMode;

    /**
     * 扫码积分来源
     **/
    public Integer Type;

    /**
     * 支付方式
     **/
    public Integer PayType;
    /**
     *
     **/
    public String RefID;
    /**
     * 外部系统类型
     **/
    public int ExternalSystemType;
    /**
     * 外部系统标签
     **/
    public List<String> ExternalTag;


    //region Overrides of BaseRequest


    //endregion

    /**
     *
     **/
    public List<BonusSku> ConsumeSku;

    /**
     * 订单优惠
     **/
    public List<ConsumePromotionCModel> ConsumePromotion;

    /**
     * 支付明细
     **/
    public List<ConsumePayCModel> ConsumePay;

    /**
     * 订单总金额=应付金额+优惠金额
     **/
    public Double TotalAmount;

    /**
     * 优惠金额
     **/
    public Double PromotionAmount;

    /**
     * 业务来源ID{开放平台：1}
     **/
    public int BusinessSourceID;

    /**
     * 业务来源自定义数据
     **/
    public String BusinessSourceData;

    /**
     * 应用渠道ID
     **/
    public String AppChannelID;
    /**
     * 应用渠道名称
     **/
    public String AppChannelName;
    /**
     * 其它条件集合
     **/
    public List<ExternalSystemDetail> ExternalSystemDetailList;

    /**
     * 消费小票图片集合
     **/
    public List<String> ConsumePhotoList;
    /**
     * 应用一级渠道
     **/
    public String Channel1;
    /**
     * 应用二级渠道
     **/
    public String Channel2;
    /**
     * 应用三级渠道
     **/
    public String Channel3;
    /**
     * 拓展渠道
     **/
    public String Expand;
    /**
     * 是否整单
     **/
    public Boolean IsComplate;
    /**
     * 交易单号
     **/
    public String TradeNO;

    /**
     * 操作人ID
     **/
    public String OpreateUserID;

    /**
     * 操作人UserName
     **/
    public String OpreateUserName;

    public String getShopCode() {
        return ShopCode;
    }

    public void setShopCode(String shopCode) {
        ShopCode = shopCode;
    }

    public Long getShopID() {
        return ShopID;
    }

    public void setShopID(Long shopID) {
        ShopID = shopID;
    }

    public String getShopName() {
        return ShopName;
    }

    public void setShopName(String shopName) {
        ShopName = shopName;
    }

    public Double getAmount() {
        return Amount;
    }

    public void setAmount(Double amount) {
        Amount = amount;
    }

    public LocalDateTime getTranslateTime() {
        return TranslateTime;
    }

    public void setTranslateTime(LocalDateTime translateTime) {
        TranslateTime = translateTime;
    }

    public String getSerialNo() {
        return SerialNo;
    }

    public void setSerialNo(String serialNo) {
        SerialNo = serialNo;
    }

    public String getPosNo() {
        return PosNo;
    }

    public void setPosNo(String posNo) {
        PosNo = posNo;
    }

    public String getOther() {
        return Other;
    }

    public void setOther(String other) {
        Other = other;
    }

    public String getRemark() {
        return Remark;
    }

    public void setRemark(String remark) {
        Remark = remark;
    }

    public String getRemark1() {
        return Remark1;
    }

    public void setRemark1(String remark1) {
        Remark1 = remark1;
    }

    public String getQuery() {
        return Query;
    }

    public void setQuery(String query) {
        Query = query;
    }

    public Integer getQueryType() {
        return QueryType;
    }

    public void setQueryType(Integer queryType) {
        QueryType = queryType;
    }

    public com.jd.mallcoo.custom.contract.base.QueryMode getQueryMode() {
        return QueryMode;
    }

    public void setQueryMode(com.jd.mallcoo.custom.contract.base.QueryMode queryMode) {
        QueryMode = queryMode;
    }

    public Integer getType() {
        return Type;
    }

    public void setType(Integer type) {
        Type = type;
    }

    public Integer getPayType() {
        return PayType;
    }

    public void setPayType(Integer payType) {
        PayType = payType;
    }

    public String getRefID() {
        return RefID;
    }

    public void setRefID(String refID) {
        RefID = refID;
    }

    public int getExternalSystemType() {
        return ExternalSystemType;
    }

    public void setExternalSystemType(int externalSystemType) {
        ExternalSystemType = externalSystemType;
    }

    public List<String> getExternalTag() {
        return ExternalTag;
    }

    public void setExternalTag(List<String> externalTag) {
        ExternalTag = externalTag;
    }

    public List<BonusSku> getConsumeSku() {
        return ConsumeSku;
    }

    public void setConsumeSku(List<BonusSku> consumeSku) {
        ConsumeSku = consumeSku;
    }

    public List<ConsumePromotionCModel> getConsumePromotion() {
        return ConsumePromotion;
    }

    public void setConsumePromotion(List<ConsumePromotionCModel> consumePromotion) {
        ConsumePromotion = consumePromotion;
    }

    public List<ConsumePayCModel> getConsumePay() {
        return ConsumePay;
    }

    public void setConsumePay(List<ConsumePayCModel> consumePay) {
        ConsumePay = consumePay;
    }

    public Double getTotalAmount() {
        return TotalAmount;
    }

    public void setTotalAmount(Double totalAmount) {
        TotalAmount = totalAmount;
    }

    public Double getPromotionAmount() {
        return PromotionAmount;
    }

    public void setPromotionAmount(Double promotionAmount) {
        PromotionAmount = promotionAmount;
    }

    public int getBusinessSourceID() {
        return BusinessSourceID;
    }

    public void setBusinessSourceID(int businessSourceID) {
        BusinessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return BusinessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        BusinessSourceData = businessSourceData;
    }

    public String getAppChannelID() {
        return AppChannelID;
    }

    public void setAppChannelID(String appChannelID) {
        AppChannelID = appChannelID;
    }

    public String getAppChannelName() {
        return AppChannelName;
    }

    public void setAppChannelName(String appChannelName) {
        AppChannelName = appChannelName;
    }

    public List<ExternalSystemDetail> getExternalSystemDetailList() {
        return ExternalSystemDetailList;
    }

    public void setExternalSystemDetailList(List<ExternalSystemDetail> externalSystemDetailList) {
        ExternalSystemDetailList = externalSystemDetailList;
    }

    public List<String> getConsumePhotoList() {
        return ConsumePhotoList;
    }

    public void setConsumePhotoList(List<String> consumePhotoList) {
        ConsumePhotoList = consumePhotoList;
    }

    public String getChannel1() {
        return Channel1;
    }

    public void setChannel1(String channel1) {
        Channel1 = channel1;
    }

    public String getChannel2() {
        return Channel2;
    }

    public void setChannel2(String channel2) {
        Channel2 = channel2;
    }

    public String getChannel3() {
        return Channel3;
    }

    public void setChannel3(String channel3) {
        Channel3 = channel3;
    }

    public String getExpand() {
        return Expand;
    }

    public void setExpand(String expand) {
        Expand = expand;
    }

    public Boolean getComplate() {
        return IsComplate;
    }

    public void setComplate(Boolean complate) {
        IsComplate = complate;
    }

    public String getTradeNO() {
        return TradeNO;
    }

    public void setTradeNO(String tradeNO) {
        TradeNO = tradeNO;
    }

    public String getOpreateUserID() {
        return OpreateUserID;
    }

    public void setOpreateUserID(String opreateUserID) {
        OpreateUserID = opreateUserID;
    }

    public String getOpreateUserName() {
        return OpreateUserName;
    }

    public void setOpreateUserName(String opreateUserName) {
        OpreateUserName = opreateUserName;
    }

    /**
     *
     **/
    public static class BonusSku {
        /**
         * 商品名称
         **/
        public String ShopName;

        /**
         * sku编号
         **/
        public String SkuNumber;

        /**
         * 商品类别
         **/
        public String ShopType;

        /**
         * 商品单价
         **/
        public double ShopUnitCost;

        /**
         * 数量
         **/
        public double ShopNumber;

        /**
         * 总价（原价）
         **/
        public double ShopTotalPrice;

        /**
         * 优惠金额
         **/
        public double DiscountsAmount;

        /**
         * 应付金额
         **/
        public double DealWithAmount;

        /**
         * 备注
         **/
        public String Remark;

        public String getShopName() {
            return ShopName;
        }

        public void setShopName(String shopName) {
            ShopName = shopName;
        }

        public String getSkuNumber() {
            return SkuNumber;
        }

        public void setSkuNumber(String skuNumber) {
            SkuNumber = skuNumber;
        }

        public String getShopType() {
            return ShopType;
        }

        public void setShopType(String shopType) {
            ShopType = shopType;
        }

        public double getShopUnitCost() {
            return ShopUnitCost;
        }

        public void setShopUnitCost(double shopUnitCost) {
            ShopUnitCost = shopUnitCost;
        }

        public double getShopNumber() {
            return ShopNumber;
        }

        public void setShopNumber(double shopNumber) {
            ShopNumber = shopNumber;
        }

        public double getShopTotalPrice() {
            return ShopTotalPrice;
        }

        public void setShopTotalPrice(double shopTotalPrice) {
            ShopTotalPrice = shopTotalPrice;
        }

        public double getDiscountsAmount() {
            return DiscountsAmount;
        }

        public void setDiscountsAmount(double discountsAmount) {
            DiscountsAmount = discountsAmount;
        }

        public double getDealWithAmount() {
            return DealWithAmount;
        }

        public void setDealWithAmount(double dealWithAmount) {
            DealWithAmount = dealWithAmount;
        }

        public String getRemark() {
            return Remark;
        }

        public void setRemark(String remark) {
            Remark = remark;
        }
    }

    /**
     * 订单优惠
     **/
    public class ConsumePromotionCModel {
        /**
         * 优惠类型
         **/
        public Integer PromotionType;
        /**
         * 优惠规则编码
         **/
        public String RuleNo;
        /**
         * 优惠码
         **/
        public String No;
        /**
         * 优惠说明
         **/
        public String Desc;
        /**
         * 优惠金额
         **/
        public double Amount;

        public Integer getPromotionType() {
            return PromotionType;
        }

        public void setPromotionType(Integer promotionType) {
            PromotionType = promotionType;
        }

        public String getRuleNo() {
            return RuleNo;
        }

        public void setRuleNo(String ruleNo) {
            RuleNo = ruleNo;
        }

        public String getNo() {
            return No;
        }

        public void setNo(String no) {
            No = no;
        }

        public String getDesc() {
            return Desc;
        }

        public void setDesc(String desc) {
            Desc = desc;
        }

        public double getAmount() {
            return Amount;
        }

        public void setAmount(double amount) {
            Amount = amount;
        }
    }

    /**
     * 支付明细
     **/
    public class ConsumePayCModel {
        /**
         * 支付方式
         **/
        public Integer PayType;
        /**
         * 支付金额
         **/
        public double Amount;
        /**
         * 支付单号
         **/
        public String PayNo;

        public Integer getPayType() {
            return PayType;
        }

        public void setPayType(Integer payType) {
            PayType = payType;
        }

        public double getAmount() {
            return Amount;
        }

        public void setAmount(double amount) {
            Amount = amount;
        }

        public String getPayNo() {
            return PayNo;
        }

        public void setPayNo(String payNo) {
            PayNo = payNo;
        }
    }

    /**
     * 其它条件
     **/
    public class ExternalSystemDetail {
        /**
         * 外部系统类型（1：猫酷BI系统，2：猫酷IMS规则）
         **/
        public Integer ExternalSystemType;
        /**
         *
         **/
        public List<String> ExternalTag;

        public Integer getExternalSystemType() {
            return ExternalSystemType;
        }

        public void setExternalSystemType(Integer externalSystemType) {
            ExternalSystemType = externalSystemType;
        }

        public List<String> getExternalTag() {
            return ExternalTag;
        }

        public void setExternalTag(List<String> externalTag) {
            ExternalTag = externalTag;
        }
    }

}
