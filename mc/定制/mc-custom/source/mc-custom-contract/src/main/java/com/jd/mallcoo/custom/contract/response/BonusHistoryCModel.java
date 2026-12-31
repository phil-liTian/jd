package com.jd.mallcoo.custom.contract.response;

import java.time.LocalDateTime;
import java.util.List;

public class BonusHistoryCModel {
    private String ID;//BonusHistoryID
    private Double bonus ;//Bonus
    private String bonusTime ;//TransactionTime
    private String bonusType ;//Type
    private String desc ;//
    private String remark1 ;//TransactionNo
    private String remark2 ;//ShopName
    private String remark3 ;//t.Amount == 0 ? "" : t.Amount.ToString(),
    private String remark4;//Remark4
    private String mallName ;//MallName
    private Double totalAmount; //TotalAmount
    private Double promotionAmount; //PromotionAmount
    private List<ConsumeSku> consumeSkuList ;//ConsumeSkuList
    private String other;

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public String getID() {
        return ID;
    }

    public void setID(String ID) {
        this.ID = ID;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(String bonusTime) {
        this.bonusTime = bonusTime;
    }

    public String getBonusType() {
        return bonusType;
    }

    public void setBonusType(String bonusType) {
        this.bonusType = bonusType;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getRemark1() {
        return remark1;
    }

    public void setRemark1(String remark1) {
        this.remark1 = remark1;
    }

    public String getRemark2() {
        return remark2;
    }

    public void setRemark2(String remark2) {
        this.remark2 = remark2;
    }

    public String getRemark3() {
        return remark3;
    }

    public void setRemark3(String remark3) {
        this.remark3 = remark3;
    }

    public String getRemark4() {
        return remark4;
    }

    public void setRemark4(String remark4) {
        this.remark4 = remark4;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }


    public Double getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(Double totalAmount) {
        this.totalAmount = totalAmount;
    }

    public Double getPromotionAmount() {
        return promotionAmount;
    }

    public void setPromotionAmount(Double promotionAmount) {
        this.promotionAmount = promotionAmount;
    }


    public List<ConsumeSku> getConsumeSkuList() {
        return consumeSkuList;
    }

    public void setConsumeSkuList(List<ConsumeSku> consumeSkuList) {
        this.consumeSkuList = consumeSkuList;
    }
}
