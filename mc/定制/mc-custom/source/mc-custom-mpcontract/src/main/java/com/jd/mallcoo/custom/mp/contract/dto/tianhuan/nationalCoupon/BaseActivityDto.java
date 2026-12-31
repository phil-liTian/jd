package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.ActivityStatusEnum;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.PaymentMethodEnum;

/**
 * @author liuxiaoqing45
 * @date 2025-08-08
 */
public class BaseActivityDto {

    /**
     * id
     */
    @JsonProperty("Id")
    private long id;

    /**
     * 券批次 ID
     */
    @JsonProperty("ThirdId")
    private  String thirdId;
    /**
     * 券名称
     */
    @JsonProperty("Name")
    private  String name;

    /**
     * 卡等级名称（以,隔开）
     */
    @JsonProperty("CardTypeNames")
    private String cardTypeNames;

    /**
     * 支付方式
     *
     */
    @JsonProperty("PaymentMethod")
    private  int paymentMethod;

    /**
     * 支付方式
     *
     */
    @JsonProperty("PaymentMethodName")
    private  String paymentMethodName;

    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private long bonus;

    /**
     * 总库存
     */
    @JsonProperty("StockCount")
    private  String  stockCount;

    /**
     * 可用库存
     */
    @JsonProperty("UsableCount")
    private  long  usableCount;
    /**
     * 权重
     */
    @JsonProperty("Rank")
    private  long rank;
    /**
     * 状态
     */
    @JsonProperty("Status")
    private  int status;

    /**
     * 状态
     */
    @JsonProperty("StatusName")
    private  String statusName;

    public String getStatusName() {
        if (this.status == ActivityStatusEnum.NORMAL.getCode()) {
            return "上架";
        } else if (this.status == ActivityStatusEnum.FREEZE.getCode()) {
            return "下架";
        } else {
            return "";
        }
    }


    /**
     * 简介
     */
    @JsonProperty("Blurb")
    private  String blurb;

    public String getThirdId() {
        return thirdId;
    }

    public void setThirdId(String thirdId) {
        this.thirdId = thirdId;
    }

    public String getBlurb() {
        return blurb;
    }

    public void setBlurb(String blurb) {
        this.blurb = blurb;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCardTypeNames() {
        return cardTypeNames;
    }

    public void setCardTypeNames(String cardTypeNames) {
        this.cardTypeNames = cardTypeNames;
    }

    public int getPaymentMethod() {
        return paymentMethod;
    }

    public void setPaymentMethod(int paymentMethod) {
        this.paymentMethod = paymentMethod;
    }

    public String getPaymentMethodName() {
        if(this.paymentMethod==PaymentMethodEnum.POINT.getCode()){
            if(this.bonus==0){
                return PaymentMethodEnum.FREE.getDesc();
            }else{
                return PaymentMethodEnum.POINT.getDesc();
            }
        }
        return CommonEnum.getEnum(this.paymentMethod, PaymentMethodEnum.class).getDesc() ;
    }

    //public void setPaymentMethodName(String paymentMethodName) {
    //    this.paymentMethodName = paymentMethodName;
    //}

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public String getStockCount() {
        return stockCount;
    }

    public void setStockCount(String stockCount) {
        this.stockCount = stockCount;
    }

    public long getUsableCount() {
        return usableCount;
    }

    public void setUsableCount(long usableCount) {
        this.usableCount = usableCount;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
