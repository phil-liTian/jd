package com.jd.paas.custom.mp.core.client.mall.dto;

import java.util.Objects;

public class ShopType {
    private int id;
    private String name;

    public ShopType(int id, String name) {
        this.id = id;
        this.name = name;
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass()!= o.getClass()) return false;
        ShopType shopType = (ShopType) o;
        return id == shopType.id &&
                Objects.equals(name, shopType.name);
    }

    @Override
    public int hashCode() {
        return Objects.hash(id, name);
    }
}
