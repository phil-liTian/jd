package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TglCardLevelEntity;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 15:44
 * @Desc TODO
 */
public class GiftInfoDetailModel extends GiftInfoModel{
    /**
     * 详情图
     */
    private List<String> detailPics;

    /**
     * 积分兑券规则
     */
    private String exchangeRule;

    /**
     * 投放券信息
     */
    private List<TglCouponInfoModel> coupons;

    /**
     * 兑换限制
     */
    private List<ExchangeLimitModel> exchangeLimit;


    public static class  ExchangeLimitModel{
        /**
         * 商场code
         */
        private String mallCode;

        /**
         * 商场名称
         */
        private String mallName;

        /**
         * 卡级别id
         */
        private String cardLevelId;

        /**
         * 卡级别
         */
        private TglCardLevelModel cardType;

        /**
         * 实际积分
         */
        private int realBonus;

        /**
         * 划线积分
         */
        private int lineBonus;


        public String getMallCode() {
            return mallCode;
        }

        public void setMallCode(String mallCode) {
            this.mallCode = mallCode;
        }

        public String getMallName() {
            return mallName;
        }

        public void setMallName(String mallName) {
            this.mallName = mallName;
        }

        public String getCardLevelId() {
            return cardLevelId;
        }

        public void setCardLevelId(String cardLevelId) {
            this.cardLevelId = cardLevelId;
        }


        public TglCardLevelModel getCardType() {
            return cardType;
        }

        public void setCardType(TglCardLevelModel cardType) {
            this.cardType = cardType;
        }

        public int getRealBonus() {
            return realBonus;
        }

        public void setRealBonus(int realBonus) {
            this.realBonus = realBonus;
        }

        public int getLineBonus() {
            return lineBonus;
        }

        public void setLineBonus(int lineBonus) {
            this.lineBonus = lineBonus;
        }
    }

    public List<String> getDetailPics() {
        return detailPics;
    }

    public void setDetailPics(List<String> detailPics) {
        this.detailPics = detailPics;
    }

    public String getExchangeRule() {
        return exchangeRule;
    }

    public void setExchangeRule(String exchangeRule) {
        this.exchangeRule = exchangeRule;
    }

    public List<TglCouponInfoModel> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<TglCouponInfoModel> coupons) {
        this.coupons = coupons;
    }

    public List<ExchangeLimitModel> getExchangeLimit() {
        return exchangeLimit;
    }

    public void setExchangeLimit(List<ExchangeLimitModel> exchangeLimit) {
        this.exchangeLimit = exchangeLimit;
    }
}
