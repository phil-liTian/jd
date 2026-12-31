package com.jd.mallcoo.open.contract.mpapi.dto;

/**
 * @author zhangzhiheng19
 */
public class AppTypeSimDTO {

    /**
     * 主键ID
     */
    private long id;

    /**
     * 类型名称
     */
    private String name;

    /**
     * 是否时基础应用类型
     */
    private boolean isBaseType;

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

    public boolean getIsBaseType() {
        return isBaseType;
    }

    public void setIsBaseType(boolean baseType) {
        isBaseType = baseType;
    }
}
