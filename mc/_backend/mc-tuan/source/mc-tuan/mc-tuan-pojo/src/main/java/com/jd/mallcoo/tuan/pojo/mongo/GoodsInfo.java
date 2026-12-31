package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.util.Map;

/**
 * 商品信息
 */
@Document(collection = "GoodsInfo")
public class GoodsInfo extends IncBaseEntity {

    /**
     * 商场编号
     */
    @Field("MallId")
    private long mallId;

    /**
     * 团购编号
     */
    @Field("TuanId")
    private long tuanId;

    /**
     * 卡券规则Id
     */
    @Field("CVRID")
    private long cvrId;

    /**
     * 投放Id
     */
    @Field("CouponPutId")
    private long couponPutId;

    /**
     * 名字
     */
    @Field("Name")
    private String name;

    /**
     * 库存比例，相对于团购库存 （暂存1）
     */
    @Field("StockRatio")
    private int stockRatio;

    /**
     * 卡券类型id
     */
    @Field("CardVoucherTypeID")
    private int cardVoucherTypeId;

    /**
     * 券单价（分）
     */
    @Field("CouponAmount")
    private long couponAmount;

    /**
     * 商场抽佣比例（百分比）,计算的抽佣金额，向下取整
     */
    @Field("MallCommissionRate")
    private BigDecimal mallCommissionRate;

    @Field("Extended")
    private Map<String, Object> extended;

    public GoodsInfo() {
        stockRatio = 1;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
        this.tuanId = tuanId;
    }

    public long getCvrId() {
        return cvrId;
    }

    public void setCvrId(long cvrId) {
        this.cvrId = cvrId;
    }

    public long getCouponPutId() {
        return couponPutId;
    }

    public void setCouponPutId(long couponPutId) {
        this.couponPutId = couponPutId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getStockRatio() {
        return stockRatio;
    }

    public void setStockRatio(int stockRatio) {
        this.stockRatio = stockRatio;
    }

    public int getCardVoucherTypeId() {
        return cardVoucherTypeId;
    }

    public void setCardVoucherTypeId(int cardVoucherTypeId) {
        this.cardVoucherTypeId = cardVoucherTypeId;
    }

    public long getCouponAmount() {
        return couponAmount;
    }

    public void setCouponAmount(long couponAmount) {
        this.couponAmount = couponAmount;
    }

    public BigDecimal getMallCommissionRate() {
        return mallCommissionRate;
    }

    public void setMallCommissionRate(BigDecimal mallCommissionRate) {
        this.mallCommissionRate = mallCommissionRate;
    }

    public Map<String, Object> getExtended() {
        return extended;
    }

    public void setExtended(Map<String, Object> extended) {
        this.extended = extended;
    }
}