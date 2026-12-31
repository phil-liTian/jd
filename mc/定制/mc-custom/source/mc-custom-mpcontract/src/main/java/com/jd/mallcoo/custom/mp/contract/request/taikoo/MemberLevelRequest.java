package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/1/8 14:10
 * @Desc TODO
 */
public class MemberLevelRequest extends BaseMallIDRequest {
    /**
     * 商户Id
     */
    private long shopId;


    /**
     * 会员卡级别id(自动生成)
     */
    private String cardLevelId;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getCardLevelId() {
        return cardLevelId;
    }

    public void setCardLevelId(String cardLevelId) {
        this.cardLevelId = cardLevelId;
    }
}
