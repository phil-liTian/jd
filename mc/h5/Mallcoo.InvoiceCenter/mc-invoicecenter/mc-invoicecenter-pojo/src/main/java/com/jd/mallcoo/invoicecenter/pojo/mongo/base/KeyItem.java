package com.jd.mallcoo.invoicecenter.pojo.mongo.base;

/**
 * @author : penghaiqing3
 * @date : 2024/3/21 14:41
 * @desc : 文件描述
 */
public class KeyItem {

    private String name;

    private String value;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public KeyItem init(String name,String value)
    {
        this.name = name;
        this.value = value;
        return this;
    }
}
