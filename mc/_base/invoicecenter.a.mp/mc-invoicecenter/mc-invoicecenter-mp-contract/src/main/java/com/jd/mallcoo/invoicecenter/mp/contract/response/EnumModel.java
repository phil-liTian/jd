package com.jd.mallcoo.invoicecenter.mp.contract.response;

/**
 * @author : penghaiqing3
 * @date : 2023/8/14 15:08
 * @desc : 文件描述
 */
public class EnumModel {
    private int key;
    private String value;

    public int getKey() {
        return key;
    }

    public void setKey(int key) {
        this.key = key;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public EnumModel(int key,String val)
    {
        this.key = key;
        this.value = val;
    }

}
