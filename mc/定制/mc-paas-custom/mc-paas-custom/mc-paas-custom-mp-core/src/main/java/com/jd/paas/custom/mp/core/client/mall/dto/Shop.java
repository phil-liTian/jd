package com.jd.paas.custom.mp.core.client.mall.dto;

public class Shop {

    private long id;
    private String name;
    private int typeID;
    private String code;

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

    public int getTypeID() {
        return typeID;
    }

    public void setTypeID(int typeID) {
        this.typeID = typeID;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
    public Shop() {}
    public Shop(long id, String name, int typeID, String code) {
        this.id = id;
        this.name = name;
        this.typeID = typeID;
        this.code = code;
    }
}
