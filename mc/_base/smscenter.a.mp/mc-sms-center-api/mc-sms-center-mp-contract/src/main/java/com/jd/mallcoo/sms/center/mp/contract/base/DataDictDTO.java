package com.jd.mallcoo.sms.center.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author lxq
 * @date 2023-05-19
 */
public class DataDictDTO {
    /// <summary>
    /// key
    /// </summary>
    @JsonProperty("Key")
    private int key ;

    /// <summary>
    /// value
    /// </summary>
    @JsonProperty("Value")
    private String value ;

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
}
