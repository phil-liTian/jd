package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import org.springframework.data.mongodb.core.mapping.Field;

public class YDGRejectReason {
    /// <summary>
    /// 原因名称
    /// </summary>
    @Field(value = "Name")
    private String name ;
    /// <summary>
    /// C端提示文案
    /// </summary>
    @Field(value = "Tip")
    private String tip;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getTip() {
        return tip;
    }

    public void setTip(String tip) {
        this.tip = tip;
    }
}
