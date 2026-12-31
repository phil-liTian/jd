package com.jd.mallcoo.sms.center.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author lxq
 * @date 2023-05-22
 */
public class SmsNonstandardArgDto {
    /**
     * 名称
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 值
     */
    @JsonProperty("Value")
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
}
