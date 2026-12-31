package com.jd.mallcoo.invoicecenter.mp.contract.response;

import java.math.BigDecimal;

/**
 * @author : penghaiqing3
 * @date : 2024/3/28 11:39
 * @desc : 文件描述
 */
public class GoodsConfigDto {
    private Long mallId;
    // 发票配置ID
    private Long configId;
    // 商品分类编码
    private String classificationCode;
    // 商品编码
    private String goodsCode;
    // 商品名称
    private String goodsName;
    // 税率
    private double taxRate;
    // 规格型号
    private String specificationModel;
    // 单位
    private String unit;

    public Long getConfigId() {
        return configId;
    }

    public void setConfigId(Long configId) {
        this.configId = configId;
    }

    public String getClassificationCode() {
        return classificationCode;
    }

    public void setClassificationCode(String classificationCode) {
        this.classificationCode = classificationCode;
    }

    public String getGoodsCode() {
        return goodsCode;
    }

    public void setGoodsCode(String goodsCode) {
        this.goodsCode = goodsCode;
    }

    public String getGoodsName() {
        return goodsName;
    }

    public void setGoodsName(String goodsName) {
        this.goodsName = goodsName;
    }

    public double getTaxRate() {
        return taxRate;
    }

    public void setTaxRate(double taxRate) {
        this.taxRate = taxRate;
    }

    public String getSpecificationModel() {
        return specificationModel;
    }

    public void setSpecificationModel(String specificationModel) {
        this.specificationModel = specificationModel;
    }

    public String getUnit() {
        return unit;
    }

    public void setUnit(String unit) {
        this.unit = unit;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}
