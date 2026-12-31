package com.jd.mallcoo.custom.mp.contract.response.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.CardTypeDto;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 17:43
 * @Desc
 */
public class ExchangeLimitDto {

    /**
     * 商户ID
     */
    private Long shopId;

    /**
     * 商场code
     */
    private String mallCode;

    /**
     * 商场code
     */
    private String mallName;

    /**
     * 卡级别
     */
    private String cardLevelId;

    /**
     * 实际积分
     */
    private int realBonus;

    /**
     * 划线积分
     */
    private int lineBonus;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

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
