package com.jd.mallcoo.custom.mp.contract.dto.jlcf;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-05-06
 */
public class ShopInfoExtDto  {

    /**
     * 商户ID
     */
    @ExcelProperty(value = "MC商户ID")
    @JsonProperty("ShopId")
    private long shopId;
    /**
     * 商户code
     */
    @ExcelProperty(value = "店铺代码")
    @JsonProperty("ShopCode")
    private  String shopCode;

    /**
     * 商户code
     */
    @ExcelProperty(value = "MC自定义编号")
    @JsonProperty("ShopCode_MC")
    private  String shopCode_mc;

    @ExcelIgnore
    @JsonProperty("Id")
    private String id;

    public String getShopCode_mc() {
        return shopCode_mc;
    }

    public void setShopCode_mc(String shopCode_mc) {
        this.shopCode_mc = shopCode_mc;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }
}
