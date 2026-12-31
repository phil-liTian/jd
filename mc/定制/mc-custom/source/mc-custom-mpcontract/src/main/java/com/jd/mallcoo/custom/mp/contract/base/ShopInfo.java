package com.jd.mallcoo.custom.mp.contract.base;

public class ShopInfo {
    /**
     * 商户ID
     */
    private long id;
    /**
     * 商户名称
     */
    private String name;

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
}
