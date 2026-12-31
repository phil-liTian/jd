package com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting;

import com.fasterxml.jackson.annotation.JsonProperty;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author lxq
 * @date 2023-04-25
 */
public class SmsNonstandardArg {
    /**
     * 名称
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;
    /**
     * 值
     */
    @Field("Value")
    @JsonProperty("Value")
    private String value;

    public SmsNonstandardArg() {
    }

    public SmsNonstandardArg(String name) {
        this.name = name;
    }

    public SmsNonstandardArg(String name, String value) {
        this.name = name;
        this.value = value;
    }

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
