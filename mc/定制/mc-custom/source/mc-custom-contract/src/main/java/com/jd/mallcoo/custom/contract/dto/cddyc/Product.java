package com.jd.mallcoo.custom.contract.dto.cddyc;

public class Product {
    /**
     * 商品编码
     */
    private String itemCode;
    /**
     * 商品价格(单价)
     */
    private Double price;
    /**
     * 商品数量
     */
    private Integer quantity;

    public String getItemCode() {
        return itemCode;
    }

    public void setItemCode(String itemCode) {
        this.itemCode = itemCode;
    }

    public Double getPrice() {
        return price;
    }

    public void setPrice(Double price) {
        this.price = price;
    }

    public Integer getQuantity() {
        return quantity;
    }

    public void setQuantity(Integer quantity) {
        this.quantity = quantity;
    }
}
