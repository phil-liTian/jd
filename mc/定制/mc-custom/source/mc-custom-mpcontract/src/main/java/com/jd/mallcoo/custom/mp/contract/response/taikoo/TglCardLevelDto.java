package com.jd.mallcoo.custom.mp.contract.response.taikoo;

/**
 * @Author penghaiqing3
 * @Date 2025/1/9 15:20
 * @Desc TODO
 */
public class TglCardLevelDto {
    /**
     * 卡级别ID
     */
    private String cardLevelId;

    /**
     * 会员卡级别名称
     */
    private String cardTypeName;

    /**
     * 会员卡级编号
     */
    private String cardTypeCode;

    public String getCardLevelId() {
        return cardLevelId;
    }

    public void setCardLevelId(String cardLevelId) {
        this.cardLevelId = cardLevelId;
    }

    public String getCardTypeName() {
        return cardTypeName;
    }

    public void setCardTypeName(String cardTypeName) {
        this.cardTypeName = cardTypeName;
    }

    public String getCardTypeCode() {
        return cardTypeCode;
    }

    public void setCardTypeCode(String cardTypeCode) {
        this.cardTypeCode = cardTypeCode;
    }
}
