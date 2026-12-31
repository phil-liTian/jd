package com.jd.mallcoo.cardvoucher.entity.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 使用按钮配置
 */
@Data
public class UseButton {

    /**
     * 券使用按钮动作类型
     * 枚举类型UseButtonType转换为int
     */
    @JsonProperty("UseButtonType")
    private int useButtonType;

    /**
     * 券使用按钮url地址
     */
    @JsonProperty("UseButtonUrl")
    private String useButtonUrl;

    /**
     * 券使用按钮名称
     */
    @JsonProperty("UseButtonName")
    private String useButtonName;
}
