package com.jd.mallcoo.invoicecenter.mp.contract.response;

/**
 * @author : penghaiqing3
 * @date : 2024/3/21 14:42
 * @desc : 文件描述
 */
public class KeyItemModel {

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

    public KeyItemModel init(String name,String value)
    {
        this.name = name;
        this.value = value;
        return this;
    }
}
