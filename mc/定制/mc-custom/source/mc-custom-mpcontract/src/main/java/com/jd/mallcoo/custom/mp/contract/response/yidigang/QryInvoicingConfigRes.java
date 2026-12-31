package com.jd.mallcoo.custom.mp.contract.response.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class QryInvoicingConfigRes extends BaseDto {

    private Boolean support = true;

    private String goodsClassCode;

    private Long goodsCode;

    private String goodsName;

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
