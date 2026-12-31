package com.jd.mallcoo.pojo.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 券 使用按钮配置
 */
public class UseButton {

    /**
     * 券使用按钮动作类型
     * 枚举类型UseButtonType转换为int
     */
    @Field("UseButtonType")
    private int useButtonType;

    /**
     * 券使用按钮url地址
     */
    @Field("UseButtonUrl")
    private String useButtonUrl;

    /**
     * 券使用按钮名字
     */
    @Field("UseButtonName")
    private String useButtonName;

    // Getters and Setters

    public int getUseButtonType() {
        return useButtonType;
    }

    public void setUseButtonType(int useButtonType) {
        this.useButtonType = useButtonType;
    }

    public String getUseButtonUrl() {
        return useButtonUrl;
    }

    public void setUseButtonUrl(String useButtonUrl) {
        this.useButtonUrl = useButtonUrl;
    }

    public String getUseButtonName() {
        return useButtonName;
    }

    public void setUseButtonName(String useButtonName) {
        this.useButtonName = useButtonName;
    }
}
