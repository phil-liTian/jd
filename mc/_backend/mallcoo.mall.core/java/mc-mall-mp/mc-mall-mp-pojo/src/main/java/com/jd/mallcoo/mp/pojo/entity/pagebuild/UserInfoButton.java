package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 用户信息按钮
 * 对应C#: UserInfoButton
 */
@Data
public class UserInfoButton {

    /**
     * 按钮类型
     * <p>枚举类型: UserInfoButtonType</p>
     */
    @Field("ButtonType")
    @JsonProperty("ButtonType")
    private Integer buttonType;

    /**
     * 是否显示
     */
    @Field("Display")
    @JsonProperty("Display")
    private Boolean display;

    public UserInfoButton() {
    }

    public UserInfoButton(Integer buttonType, Boolean display) {
        this.buttonType = buttonType;
        this.display = display;
    }

    public UserInfoButton(Integer buttonTypeCode, boolean display) {
        this.buttonType = buttonTypeCode;
        this.display = display;
    }

    public UserInfoButton(int code, boolean b) {
        this.buttonType = code;
        this.display = b;
    }
}
