package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @Author penghaiqing3
 * @Date 2026/4/3 14:36
 * @Desc TODO
 */
public class VicChangeProductDto {

    @JsonProperty("productId")
    private Long productId;

    @JsonProperty("number")
    private Integer number;


    public Long getProductId() {
        return productId;
    }

    public void setProductId(Long productId) {
        this.productId = productId;
    }

    public Integer getNumber() {
        return number;
    }

    public void setNumber(Integer number) {
        this.number = number;
    }
}
