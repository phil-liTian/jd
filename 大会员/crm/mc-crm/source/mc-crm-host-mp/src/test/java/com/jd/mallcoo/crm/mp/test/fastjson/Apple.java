package com.jd.mallcoo.crm.mp.test.fastjson;

import java.math.BigDecimal;

/**
 * @author yuanchengman
 * @date 2022-10-08
 */
public class Apple implements Fruit{
    private BigDecimal price;

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }
}
