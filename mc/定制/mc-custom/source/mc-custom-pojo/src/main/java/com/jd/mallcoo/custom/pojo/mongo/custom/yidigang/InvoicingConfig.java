package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "InvoicingConfig")
public class InvoicingConfig extends BaseMallIdEntity {

    /**
     * 0: 颐堤港月租车
     * 1：星河储值卡
     */
    @Field(value = "BusinessType")
    private int businessType;

    public int getBusinessType() {
        return businessType;
    }

    public void setBusinessType(int businessType) {
        this.businessType = businessType;
    }

    @Field(value = "IsSupport")
    private Boolean support;

    @Field(value = "GoodsClassCode")
    private String goodsClassCode;

    @Field(value = "GoodsCode")
    private Long goodsCode;

    @Field(value = "GoodsName")
    private String goodsName;

    @Field(value = "Rate")
    private Integer rate;

    public Boolean getSupport() {
        return support;
    }

    public void setSupport(Boolean support) {
        this.support = support;
    }

    public String getGoodsClassCode() {
        return goodsClassCode;
    }

    public void setGoodsClassCode(String goodsClassCode) {
        this.goodsClassCode = goodsClassCode;
    }

    public Long getGoodsCode() {
        return goodsCode;
    }

    public void setGoodsCode(Long goodsCode) {
        this.goodsCode = goodsCode;
    }

    public String getGoodsName() {
        return goodsName;
    }

    public void setGoodsName(String goodsName) {
        this.goodsName = goodsName;
    }

    public Integer getRate() {
        return rate;
    }

    public void setRate(Integer rate) {
        this.rate = rate;
    }
}
